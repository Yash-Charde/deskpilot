namespace Tickets.Api.Models;

public enum TicketCategory { Billing, Technical, Account, HrPayroll }
public enum TicketStatus { Open, InProgress, Resolved, Closed }
public enum ReopenState { Requested, Approved, Rejected }
public enum ResolutionReason { Solved, QuestionAnswered, Duplicate, NoResponse, CannotReproduce, Other }

public class Ticket
{
    public static readonly TimeSpan ReopenWindow = TimeSpan.FromHours(48);
    public static readonly TimeSpan ReopenGrace = TimeSpan.FromMinutes(15);
    public const int ArchiveAfterMonths = 6;
    public Guid Id { get; init; } = Guid.NewGuid();
    public int Number { get; private set; }
    public required Guid CustomerId { get; init; }
    public required string CustomerName { get; init; }
    public required Guid CreatedById { get; init; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public TicketCategory Category { get; set; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; }

    public Guid? ReferenceToId { get; init; }

    public TicketStatus Status { get; private set; } = TicketStatus.Open;
    public Guid? ClaimedById { get; private set; }
    public string? ClaimedByName { get; private set; }
    public DateTime? ClaimedAt { get; private set; }
    public Guid? ResolvedById { get; private set; }
    public DateTime? ResolvedAt { get; private set; }

    public ResolutionReason? ResolutionReason { get; private set; }
    public string? ResolutionNote { get; private set; }
    public ReopenState? Reopen { get; private set; }
    public DateTime? ReopenRequestedAt { get; private set; }
    public string? ReopenReason { get; private set; }
    public string? ReopenAnswer { get; private set; }

    public bool Claim(Guid agentId, string agentName, DateTime now)
    {
        if (Status != TicketStatus.Open) return false;
        Status = TicketStatus.InProgress;
        ClaimedById = agentId;
        ClaimedByName = agentName;
        ClaimedAt = now;
        return true;
    }

    public bool Unclaim()
    {
        if (Status != TicketStatus.InProgress || Reopen == ReopenState.Approved) return false;
        Status = TicketStatus.Open;
        ClaimedById = null;
        ClaimedByName = null;
        ClaimedAt = null;
        return true;
    }

    public bool Resolve(Guid agentId, ResolutionReason reason, string? note, DateTime now)
    {
        if (Status != TicketStatus.InProgress) return false;
        Status = TicketStatus.Resolved;
        ResolvedById = agentId;
        ResolvedAt = now;
        ResolutionReason = reason;
        ResolutionNote = note;
        return true;
    }

    public bool CanBeHandledBy(Guid userId, bool isManager) => isManager || ClaimedById == userId;

    public bool Reassign(Guid agentId, string agentName, DateTime now)
    {
        if (Status != TicketStatus.InProgress || ClaimedById == agentId) return false;
        ClaimedById = agentId;
        ClaimedByName = agentName;
        ClaimedAt = now;
        return true;

    }

    public bool RequestReopen(string reason, DateTime now)
    {
        if (Status != TicketStatus.Resolved || Reopen is not null) return false;
        if (now - ResolvedAt > ReopenWindow + ReopenGrace) return false;
        Reopen = ReopenState.Requested;
        ReopenReason = reason;
        ReopenRequestedAt = now;
        return true;
    }

    public bool ApproveReopen(bool isAdmin)
    {
        if (Status != TicketStatus.Resolved) return false;
        if (Reopen != ReopenState.Requested && !isAdmin) return false;

        Reopen = ReopenState.Approved;
        Status = TicketStatus.InProgress;
        ResolvedById = null;
        ResolvedAt = null;
        ResolutionReason = null;
        ResolutionNote = null;
        return true;
    }

    public bool RejectReopen(string answer)
    {
        if (Status != TicketStatus.Resolved) return false;
        if (Reopen != ReopenState.Requested) return false;

        Reopen = ReopenState.Rejected;
        ReopenAnswer = answer;

        return true;
    }

    public bool Close(DateTime now)
    {
        if (Status != TicketStatus.Resolved) return false;
        if (Reopen == ReopenState.Requested) return false;
        if (now - ResolvedAt <= ReopenWindow + ReopenGrace) return false;
        Status = TicketStatus.Closed;
        return true;
    }
}