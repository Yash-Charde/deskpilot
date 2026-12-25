namespace Tickets.Api.Models;

public enum TicketCategory { Billing, Technical, Account, HrPayroll }
public enum TicketStatus { Open, InProgress, Resolved }
public enum ResolutionReason { Solved, QuestionAnswered, Duplicate, NoResponse, CannotReproduce, Other }

public class Ticket
{
    public static readonly TimeSpan UndoWindow = TimeSpan.FromDays(7);
    public const int ArchiveAfterMonths = 6;
    public Guid Id { get; init; } = Guid.NewGuid();
    public required Guid CustomerId { get; init; }
    public required Guid CreatedById { get; init; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public TicketCategory Category { get; set; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; }

    public Guid? ReferenceToId { get; init; }

    public TicketStatus Status { get; private set; } = TicketStatus.Open;
    public DateTime? ResolvedAt { get; private set; }

    public ResolutionReason? ResolutionReason { get; private set; }
    public string? ResolutionNote { get; private set; }

    public bool Start()
    {
        if (Status != TicketStatus.Open) return false;
        Status = TicketStatus.InProgress;
        return true;
    }

    public bool Resolve(ResolutionReason reason, string? note, DateTime now)
    {
        if (Status == TicketStatus.Resolved) return false;
        Status = TicketStatus.Resolved;
        ResolvedAt = now;
        ResolutionReason = reason;
        ResolutionNote = note;
        return true;
    }

    public bool UndoResolve(DateTime now)
    {
        if (Status != TicketStatus.Resolved || now - ResolvedAt > UndoWindow) return false;
        Status = TicketStatus.InProgress;
        ResolvedAt = null;
        ResolutionReason = null;
        ResolutionNote = null;
        return true;
    }
}