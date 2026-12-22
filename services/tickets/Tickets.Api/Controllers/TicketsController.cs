using System.Collections.Concurrent; // ConcurrentDictionary
using Microsoft.AspNetCore.Mvc;      // ControllerBase, HttpGet, Ok, NotFound...
using Tickets.Api.Models;            // our Ticket and CreateTicketRequest

namespace Tickets.Api.Controllers;

// Adds API behavior, such as an automatic 400 when the input is invalid
[ApiController]
// Every URL in this class starts with /api/tickets
[Route("api/tickets")]
public class TicketsController : ControllerBase // gives us Ok(), NotFound(), Created()
{
    // static: ASP.NET creates a new controller for every request,
    // so without static the tickets would vanish after each one.
    // ConcurrentDictionary: safe when many requests arrive together.
    // Temporary: PostgreSQL replaces this in Step 4.
    private static readonly ConcurrentDictionary<Guid, Ticket> Store = new();

    // GET /api/tickets: return all tickets, newest first
    [HttpGet]
    public ActionResult<IEnumerable<Ticket>> GetAll() =>
        Ok(Store.Values.OrderByDescending(t => t.CreatedAt));

    // GET /api/tickets/{id}: return one ticket
    // ":guid" means the URL only matches if the id is a valid GUID
    [HttpGet("{id:guid}")]
    public ActionResult<Ticket> GetById(Guid id)
    {
        // "Ticket?" means: this may be a Ticket, or it may be null (nothing)
        if (!Store.TryGetValue(id, out Ticket? ticket))
        {
            return NotFound(); // stop here with a 404
        }

        return Ok(ticket); // found: send back the ticket
    }

    // POST /api/tickets: create a ticket
    [HttpPost]
    public ActionResult<Ticket> Create(CreateTicketRequest request)
    {
        // Copy only the fields a caller may set.
        // Id, Status and CreatedAt get safe defaults in the Ticket class.
        var ticket = new Ticket
        {
            Title = request.Title,
            Description = request.Description,
            Category = request.Category
        };

        Store[ticket.Id] = ticket; // save it, using its Id as the key

        // 201 Created, plus a Location header saying where to find it
        return Created($"/api/tickets/{ticket.Id}", ticket);
    }
}