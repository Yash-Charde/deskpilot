using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Tickets.Api.Data;
using Tickets.Api.Models;

namespace Tickets.Api.Controllers;

[ApiController]
[Route("api/tickets")]
public class TicketsController(TicketsDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<Ticket>>> GetAll([FromQuery] TicketQuery query, CancellationToken cancellationToken)
    {
        IQueryable<Ticket> tickets = db.Tickets.AsNoTracking();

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
        var ticket = await db.Tickets
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (ticket is null)
        {
            return NotFound();
        }

        return Ok(ticket);
    }

    [HttpPost]
    public async Task<ActionResult<Ticket>> Create(CreateTicketRequest request, CancellationToken cancellationToken)
    {
        if (request.ReferenceToId is Guid previousId)
        {
            var isResolved = await db.Tickets.AnyAsync(
                t => t.Id == previousId && t.Status == TicketStatus.Resolved, cancellationToken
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
            ReferenceToId = request.ReferenceToId
        };

        db.Tickets.Add(ticket);
        await db.SaveChangesAsync(cancellationToken);

        return Created($"/api/tickets/{ticket.Id}", ticket);
    }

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