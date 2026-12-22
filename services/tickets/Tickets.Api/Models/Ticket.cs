namespace Tickets.Api.Models;

public enum TicketCategory { Billing, Technical, Account, HrPayroll }
public enum TikcetStatus { Open, InProgress, Resolved }

public class Ticket
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Title { get; set; }
    public required string Description { get; set; }
    public TicketCategory Category { get; set; }
    public TikcetStatus Status { get; set; } = TikcetStatus.Open;
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
}