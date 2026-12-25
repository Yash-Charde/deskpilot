using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Tickets.Api.Data;
using Tickets.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Tickets.Api.Auth;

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
    public async Task<ActionResult<Ticket>> Create(CreateTicketRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        Guid customerId;

        if (User.IsStaff())
        {
            if (request.CustomerId is null)
            {
                ModelState.AddModelError(nameof(request.CustomerId), "Choose the customer this ticket is for.");
                return ValidationProblem(ModelState);
            }
            customerId = request.CustomerId.Value;
        }
        else
        {
            customerId = userId;
        }

        if (request.ReferenceToId is Guid previousId)
        {
            var isResolved = await db.Tickets.AnyAsync(
                t => t.Id == previousId && t.CustomerId == customerId && t.Status == TicketStatus.Resolved, cancellationToken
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
            CreatedById = userId,
        };

        db.Tickets.Add(ticket);
        await db.SaveChangesAsync(cancellationToken);

        return Created($"/api/tickets/{ticket.Id}", ticket);
    }

    [Authorize(Roles = Roles.Staff)]
    [HttpPost("{id:guid}/start")]
    public async Task<ActionResult<Ticket>> Start(Guid id, CancellationToken cancellationToken)
    {
        var ticket = await db.Tickets.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (ticket is null) return NotFound();

        if (!ticket.Start())
            return Problem(statusCode: 409, title: "Only an open ticket can be started.");
        
        await db.SaveChangesAsync(cancellationToken);
        return Ok(ticket);
    }

    [Authorize(Roles = Roles.Staff)]
    [HttpPost("{id:guid}/resolve")]
    public async Task<ActionResult<Ticket>> Resolve(Guid id, ResolveTicketRequest request, CancellationToken cancellationToken)
    {
        var ticket = await db.Tickets.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (ticket is null) return NotFound();

        if (!ticket.Resolve(request.Reason!.Value, request.Note, DateTime.UtcNow))
            return Problem(statusCode: 409, title: "This ticket is already resolved.");

        await db.SaveChangesAsync(cancellationToken);
        return Ok(ticket);
    }

    [Authorize(Roles = Roles.Staff)]
    [HttpPost("{id:guid}/undo-resolve")]
    public async Task<ActionResult<Ticket>> UndoResolve(Guid id, CancellationToken cancellationToken)
    {
        var ticket = await db.Tickets.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (ticket is null) return NotFound();

        var isReferenced = await db.Tickets.AnyAsync(t => t.ReferenceToId == id, cancellationToken);
        if (isReferenced)
            return Problem(statusCode: 409, title: "Another ticket already refers to this one.");

        if (!ticket.UndoResolve(DateTime.UtcNow))
            return Problem(statusCode: 409, title: "Only a ticket resolved in the last 7 days can be opened again.");

        await db.SaveChangesAsync(cancellationToken);
        return Ok(ticket);
    }
}