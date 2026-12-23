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
    public async Task<ActionResult<IEnumerable<Ticket>>> GetAll(CancellationToken cancellationToken)
    {
        var tickets = await db.Tickets
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);

        return Ok(tickets);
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
        var ticket = new Ticket
        {
            Title = request.Title,
            Description = request.Description,
            Category = request.Category!.Value
        };

        db.Tickets.Add(ticket);
        await db.SaveChangesAsync(cancellationToken);

        return Created($"/api/tickets/{ticket.Id}", ticket);
    }
}