using System.Collections.Concurrent; 
using Microsoft.AspNetCore.Mvc; // ControllerBase, HttpGet, Ok, NotFound, Created
using Tickets.Api.Models;

namespace Tickets.Api.Controllers;

// Adds API behavior, such as an automatic 400 when the input is invalid
[ApiController]
[Route("api/tickets")]
public class TicketsController : ControllerBase
{
    // static: ASP.NET creates a new controller for every request,
    // so without static the tickets would vanish after each one.
    // ConcurrentDictionary: safe when many requests arrive together.
    private static readonly ConcurrentDictionary<Guid, Ticket> Store = new();

    [HttpGet]
    public ActionResult<IEnumerable<Ticket>> GetAll() =>
        Ok(Store.Values.OrderByDescending(t => t.CreatedAt));

    [HttpGet("{id:guid}")]
    public ActionResult<Ticket> GetById(Guid id)
    {
        if (!Store.TryGetValue(id, out Ticket? ticket))
        {
            return NotFound();
        }

        return Ok(ticket);
    }

    [HttpPost]
    public ActionResult<Ticket> Create(CreateTicketRequest request)
    {
        var ticket = new Ticket
        {
            Title = request.Title,
            Description = request.Description,
            Category = request.Category!.Value
        };

        Store[ticket.Id] = ticket;

        return Created($"/api/tickets/{ticket.Id}", ticket);
    }
}