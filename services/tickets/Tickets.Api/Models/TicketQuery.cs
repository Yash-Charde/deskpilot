using System.ComponentModel.DataAnnotations;

namespace Tickets.Api.Models;

public class TicketQuery
{
    public TicketStatus? Status { get; init; }
    public TicketCategory? Category { get; init; }
    public ReopenState? Reopen { get; init; }

    [Range(1, 10_000)]
    public int Page { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 20;

    public bool IncludeArchived { get; init; }
}