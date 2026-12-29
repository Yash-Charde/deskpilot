using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Tickets.Api.Data;
using Tickets.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Tickets.Api.Auth;
using Tickets.Api.Services;

namespace Tickets.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/tickets")]
public class TicketsController(TicketsDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<Ticket>>> GetAll([FromQuery] TicketQuery query, CancellationToken cancellationToken)
    {
        IQueryable<Ticket> tickets = db.Tickets.AsNoTracking();

        var userId = User.GetUserId();

        if (!User.IsStaff())
        {
            tickets = tickets.Where(t => t.CustomerId == userId);
        } 

        if (query.Status is TicketStatus status)
            tickets = tickets.Where(t => t.Status == status);
        
        if (query.Category is TicketCategory category)
            tickets = tickets.Where(t => t.Category == category);
        
        if (query.Reopen is ReopenState reopen)
            tickets = tickets.Where(t => t.Reopen == reopen);

        if (!query.IncludeArchived)
        {
            var archiveDate = DateTime.UtcNow.AddMonths(-Ticket.ArchiveAfterMonths);
            tickets = tickets.Where(t => t.ResolvedAt == null || t.ResolvedAt > archiveDate);
        }

        var totalCount = await tickets.CountAsync(cancellationToken);

        var items = await tickets
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return Ok(new PagedResult<Ticket>(items, query.Page, query.PageSize, totalCount));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Ticket>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var isStaff = User.IsStaff();

        var ticket = await db.Tickets
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id && (isStaff || t.CustomerId == userId), cancellationToken);

        if (ticket is null)
        {
            return NotFound();
        }

        return Ok(ticket);
    }

    [HttpPost]
    public async Task<ActionResult<Ticket>> Create(CreateTicketRequest request, [FromServices] IdentityClient identity, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        Guid customerId;
        string customerName;

        if (User.IsStaff())
        {
            if (request.CustomerId is null)
            {
                ModelState.AddModelError(nameof(request.CustomerId), "Choose the customer this ticket is for.");
                return ValidationProblem(ModelState);
            }

            CustomerInfo? customer;
            try
            {
                customer = await identity.GetCustomerAsync(
                    request.CustomerId.Value, Request.Headers.Authorization.ToString(), cancellationToken
                );
            }
            catch (IdentityUnavailableException)
            {
                return Problem(statusCode: 503, title: "The customer could not be checked, so no ticket was created. Try again soon.");
            }

            if (customer is null)
            {
                ModelState.AddModelError(nameof(request.CustomerId), "Choose an existing customer.");
                return ValidationProblem(ModelState);
            }

            customerId = customer.Id;
            customerName = customer.FullName;
        }
        else
        {
            customerId = userId;
            customerName = User.GetUserName();
        }

        if (request.ReferenceToId is Guid previousId)
        {
            var isResolved = await db.Tickets.AnyAsync(
                t => t.Id == previousId && t.CustomerId == customerId
                && (t.Status == TicketStatus.Resolved || t.Status == TicketStatus.Closed), cancellationToken
            );
            var hasReference = await db.Tickets.AnyAsync(
                t => t.ReferenceToId == previousId, cancellationToken
            );

            if (!isResolved || hasReference)
            {
                ModelState.AddModelError(nameof(request.ReferenceToId), "Must be a resolved ticket that has no reference yet.");
                return ValidationProblem(ModelState);
            }
        }
        var ticket = new Ticket
        {
            Title = request.Title,
            Description = request.Description,
            Category = request.Category!.Value,
            ReferenceToId = request.ReferenceToId,
            CustomerId = customerId,
            CustomerName = customerName,
            CreatedById = userId,
        };

        db.Tickets.Add(ticket);
        AddEvent(ticket, TicketEventType.Created);
        await db.SaveChangesAsync(cancellationToken);

        return Created($"/api/tickets/{ticket.Id}", ticket);
    }

    [Authorize(Roles = Roles.CanClaim)]
    [HttpPost("{id:guid}/claim")]
    public async Task<ActionResult<Ticket>> Claim(Guid id, CancellationToken cancellationToken)
    {
        var ticket = await db.Tickets.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (ticket is null) return NotFound();

        if (!ticket.Claim(User.GetUserId(), User.GetUserName(), DateTime.UtcNow))
            return Problem(statusCode: 409, title: "Only an open ticket can be claimed.");

        AddEvent(ticket, TicketEventType.Claimed);

        if (!await TrySaveAsync(cancellationToken))
            return Problem(statusCode: 409, title: "Someone else just changed this ticket. Refresh and try again.");
        
        return Ok(ticket);
    }

    [Authorize(Roles = Roles.CanClaim)]
    [HttpPost("{id:guid}/unclaim")]
    public async Task<ActionResult<Ticket>> UnClaim(Guid id, UnclaimTicketRequest request, CancellationToken cancellationToken)
    {
        var ticket = await db.Tickets.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (ticket is null) return NotFound();

        if (ticket.Status != TicketStatus.InProgress)
            return Problem(statusCode: 409, title: "Only an in-progress ticket can be unclaimed.");

        if (!ticket.CanBeHandledBy(User.GetUserId(), User.IsManager()))
            return Problem(statusCode: 403, title: "Only the agent who claimed this ticket, or an admin, can unclaim it.");

        if (!ticket.Unclaim())
            return Problem(statusCode: 409, title: "A ticket that was sent back can't be unclaimed.");

        AddEvent(ticket, TicketEventType.Unclaimed, request.Comment);

        if (!await TrySaveAsync(cancellationToken))
            return Problem(statusCode: 409, title: "Someone else just changed this ticket. Refresh and try again.");

        return Ok(ticket);
    }

    [Authorize(Roles = Roles.Staff)]
    [HttpPost("{id:guid}/resolve")]
    public async Task<ActionResult<Ticket>> Resolve(Guid id, ResolveTicketRequest request, CancellationToken cancellationToken)
    {
        var ticket = await db.Tickets.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (ticket is null) return NotFound();

        if (ticket.Status != TicketStatus.InProgress)
            return Problem(statusCode: 409, title: "Only a claimed ticket can be resolved.");

        if (!ticket.CanBeHandledBy(User.GetUserId(), User.IsManager()))
            return Problem(statusCode: 403, title: "Only the agent who claimed this ticket, a team lead or an admin, can resolve it.");

        ticket.Resolve(User.GetUserId(), request.Reason!.Value, request.Note, DateTime.UtcNow);
        AddEvent(ticket, TicketEventType.Resolved, request.Note);

        if (!await TrySaveAsync(cancellationToken))
            return Problem(statusCode: 409, title: "Someone else just changed this ticket. Refresh and try again.");

        return Ok(ticket);
    }

    [Authorize(Roles = Roles.Managers)]
    [HttpPost("{id:guid}/assign")]
    public async Task<ActionResult<Ticket>> Assign(
        Guid id, AssignTicketRequest request, [FromServices] IdentityClient identity, CancellationToken cancellationToken)
    {
        var ticket = await db.Tickets.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (ticket is null) return NotFound();

        if (ticket.Status != TicketStatus.InProgress)
            return Problem(statusCode: 409, title: "Only an in-progress ticket can be moved to another agent.");
        
        if (ticket.ClaimedById == request.AgentId)
            return Problem(statusCode: 409, title: "This agent already has the ticket.");

        AgentInfo? agent;
        try
        {
            agent = await identity.GetAgentAsync(
                request.AgentId!.Value, Request.Headers.Authorization.ToString(), cancellationToken);
        }
        catch (IdentityUnavailableException)
        {
            return Problem(statusCode: 503, title: "The agent could not be checked, so nothing was changed. Try again soon.");
        }

        if (agent is null)
        {
            ModelState.AddModelError(nameof(request.AgentId), "Choose an existing agent.");
            return ValidationProblem(ModelState);
        }

        ticket.Reassign(agent.Id, agent.FullName, DateTime.UtcNow);
        AddEvent(ticket, TicketEventType.Reassigned, request.Comment, agent);

        if (!await TrySaveAsync(cancellationToken))
            return Problem(statusCode: 409, title: "Someone else just changed this ticket. Refresh and try again.");

        return Ok(ticket);
    }

    [Authorize(Roles = Roles.Customer)]
    [HttpPost("{id:guid}/reopen-request")]
    public async Task<ActionResult<Ticket>> RequestReopen(Guid id, ReasonRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();

        var ticket = await db.Tickets.FirstOrDefaultAsync(t => t.Id == id && t.CustomerId == userId, cancellationToken);
        if (ticket is null) return NotFound();

        if (await db.Tickets.AnyAsync(t => t.ReferenceToId == id, cancellationToken))
            return Problem(statusCode: 409, title: "Another ticket already refers to this one.");

        if (!ticket.RequestReopen(request.Reason, DateTime.UtcNow))
            return Problem(statusCode: 409, title: "This ticket can't be reopened. Create a new ticket that refers to it.");

        AddEvent(ticket, TicketEventType.ReopenRequested, request.Reason);

        if (!await TrySaveAsync(cancellationToken))
            return Problem(statusCode: 409, title: "Someone else just changed this ticket. Refresh and try again.");

        return Ok(ticket);
    }

    [Authorize(Roles = Roles.Managers)]
    [HttpPost("{id:guid}/reopen-request/approve")]
    public async Task<ActionResult<Ticket>> ApproveReopen(Guid id, CancellationToken cancellationToken)
    {
        var ticket = await db.Tickets.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (ticket is null) return NotFound();

       if (!ticket.ApproveReopen(User.IsInRole(Roles.Admin)))
        return Problem(statusCode: 409, title: "This ticket has no reopen request waiting.");

        AddEvent(ticket, TicketEventType.ReopenApproved);

        if (!await TrySaveAsync(cancellationToken))
            return Problem(statusCode: 409, title: "Someone else just changed this ticket. Refresh and try again.");
        
        return Ok(ticket);
    }

    [Authorize(Roles = Roles.Managers)]
    [HttpPost("{id:guid}/reopen-request/reject")]
    public async Task<ActionResult<Ticket>> RejectReopen(Guid id, ReasonRequest request, CancellationToken cancellationToken)
    {
        var ticket = await db.Tickets.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (ticket is null) return NotFound();

       if (!ticket.RejectReopen(request.Reason))
        return Problem(statusCode: 409, title: "This ticket has no reopen request waiting.");

        AddEvent(ticket, TicketEventType.ReopenRejected, request.Reason);

        if (!await TrySaveAsync(cancellationToken))
            return Problem(statusCode: 409, title: "Someone else just changed this ticket. Refresh and try again.");
        
        return Ok(ticket);
    }

    [Authorize(Roles = Roles.Staff)]
    [HttpGet("{id:guid}/history")]
    public async Task<ActionResult<IEnumerable<TicketEvent>>> GetHistory(Guid id, CancellationToken cancellationToken) =>
        Ok(await db.TicketEvents.AsNoTracking()
            .Where(e => e.TicketId == id)
            .OrderBy(e => e.CreatedAt)
            .ToListAsync(cancellationToken));

    private void AddEvent(Ticket ticket, TicketEventType type, string? comment = null, AgentInfo? assignedTo = null) =>
        db.TicketEvents.Add(new TicketEvent
        {
            TicketId = ticket.Id,
            Type = type,
            UserId = User.GetUserId(),
            UserName = User.GetUserName(),
            Comment = comment,
            AssignedToId = assignedTo?.Id,
            AssignedToName = assignedTo?.FullName
        });

    private async Task<bool> TrySaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
    }
}