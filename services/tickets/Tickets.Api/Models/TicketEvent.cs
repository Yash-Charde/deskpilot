namespace Tickets.Api.Models;

public enum TicketEventType { Created, Claimed, Unclaimed, Resolved, Resolve, ReopenRequested, ReopenApproved, ReopenRejected, Closed }

public class TicketEvent
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required Guid TicketId { get; init; }
    public required TicketEventType Type { get; init; }
    public required Guid UserId { get; init; }
    public required string UserName { get; init; }
    public string? Comment { get; init; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
}