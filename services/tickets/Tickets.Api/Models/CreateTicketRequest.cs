using System.ComponentModel.DataAnnotations;

namespace Tickets.Api.Models;

public record CreateTicketRequest(
    [Required, MaxLength(120)] string Title,
    [Required, MaxLength(4000)] string Description,
    [Required] TicketCategory? Category,
    Guid? ReferenceToId,
    Guid? CustomerId
);