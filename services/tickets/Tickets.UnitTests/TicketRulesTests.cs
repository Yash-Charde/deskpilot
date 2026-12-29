using Tickets.Api.Models;

namespace Tickets.UnitTests;

public class TicketRulesTests
{
    private static readonly DateTime Now = new(2026, 12, 24, 10, 0, 0, DateTimeKind.Utc);
    private static readonly Guid AgentId = Guid.NewGuid();

    private static Ticket NewTicket() => new()
    {
        Title = "Test",
        Description = "Test",
        Category = TicketCategory.Technical,
        CustomerId = Guid.NewGuid(),
        CustomerName = "Test Customer",
        CreatedById = Guid.NewGuid(),
    };

    private static Ticket ClaimedTicket()
    {
        var ticket = NewTicket();
        ticket.Claim(AgentId, "Test Agent", Now);
        return ticket;
    }

    private static Ticket ResolvedTicket()
    {
        var ticket = ClaimedTicket();
        ticket.Resolve(AgentId, ResolutionReason.Solved, "Test", Now);
        return ticket;
    }

    [Fact]
    public void Claim_OpenTicket_BecomesInProgress()
    {
        var ticket = NewTicket();

        var started = ticket.Claim(AgentId, "Test Agent", Now);

        Assert.True(started);
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
    }

    [Fact]
    public void Resolve_ClaimedTicket_SavesReasonNoteAndDate()
    {
        var ticket = ClaimedTicket();

        var resolved = ticket.Resolve(AgentId, ResolutionReason.Solved, "Reset password", Now);

        Assert.True(resolved);
        Assert.Equal(TicketStatus.Resolved, ticket.Status);
        Assert.Equal(ResolutionReason.Solved, ticket.ResolutionReason);
        Assert.Equal("Reset password", ticket.ResolutionNote);
        Assert.Equal(Now, ticket.ResolvedAt);
    }

    [Fact]
    public void Resolve_AlreadyResolved_KeepFirstReason()
    {
        var ticket = ClaimedTicket();
        ticket.Resolve(AgentId, ResolutionReason.Solved, null, Now);

        var resolvedAgain = ticket.Resolve(AgentId, ResolutionReason.Duplicate, null, Now);

        Assert.False(resolvedAgain);
        Assert.Equal(ResolutionReason.Solved, ticket.ResolutionReason);
    }

    [Fact]
    public void Claim_ResolvedTicket_ReturnsFalse()
    {
        var ticket = ClaimedTicket();
        ticket.Resolve(AgentId, ResolutionReason.Solved, null, Now);

        var started = ticket.Claim(AgentId, "Test Agent", Now);

        Assert.False(started);
        Assert.Equal(TicketStatus.Resolved, ticket.Status);
    }

    [Fact]
    public void Resolve_OpenTicket_ReturnsFalse()
    {
        var ticket = NewTicket();
        
        var resolved = ticket.Resolve(AgentId, ResolutionReason.Solved, null, Now);

        Assert.False(resolved);
        Assert.Equal(TicketStatus.Open, ticket.Status);
    }

    [Fact]
    public void Unclaim_ClaimedTicket_GoesBackToOpen()
    {
        var ticket = ClaimedTicket();

        var unclaim = ticket.Unclaim();

        Assert.True(unclaim);
        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Null(ticket.ClaimedById);
    }

    [Theory]
    [InlineData(2880, true)]
    [InlineData(2895, true)]
    [InlineData(2896, false)]
    public void RequestReopen_IsAllowedUntilDeadline(int minutesLater, bool expected)
    {
        var ticket = ResolvedTicket();

        Assert.Equal(expected, ticket.RequestReopen("Still broken", Now.AddMinutes(minutesLater)));
    }

    [Fact]
    public void ApproveReopen_SendsTicketBackToSameAgent()
    {
        var ticket = ResolvedTicket();
        ticket.RequestReopen("Still broken", Now);

        Assert.True(ticket.ApproveReopen(isAdmin: false));
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        Assert.Equal(AgentId, ticket.ClaimedById);
        Assert.Null(ticket.ResolvedAt);
        Assert.False(ticket.Unclaim());
    }

    [Fact]
    public void RequestReopen_AfterOneReopen_ReturnsFalse()
    {
        var ticket = ResolvedTicket();
        ticket.RequestReopen("Still broken", Now);

        Assert.True(ticket.ApproveReopen(isAdmin: false));
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        Assert.Equal(AgentId, ticket.ClaimedById);
        Assert.Null(ticket.ResolvedAt);
        Assert.True(ticket.Resolve(AgentId, ResolutionReason.Solved, "Resolve again", Now));
        Assert.False(ticket.RequestReopen("Reopen again", Now));
    }

    [Fact]
    public void Close_WithWaitingRequest_ReturnsFalse()
    {
        var ticket = ResolvedTicket();
        ticket.RequestReopen("Still broken", Now);

        Assert.False(ticket.Close(Now.AddDays(3)));
        Assert.Equal(TicketStatus.Resolved, ticket.Status);
    }

    [Fact]
    public void Close_AfterDeadline_BecomesClosed()
    {
        var ticket = ResolvedTicket();

        Assert.True(ticket.Close(Now.AddDays(3)));
        Assert.Equal(TicketStatus.Closed, ticket.Status);
    }

    [Fact]
    public void Reassign_InProgressTicket_ChangesAgent()
    {
        var ticket = ClaimedTicket();
        var newAgentId = Guid.NewGuid();
        ticket.Reassign(newAgentId, "New Test Agent", Now);

        Assert.Equal(newAgentId, ticket.ClaimedById);
        Assert.Equal("New Test Agent", ticket.ClaimedByName);
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
    }

    [Fact]
    public void Reassign_SameAgent_ReturnsFalse()
    {
        var ticket = ClaimedTicket();
        var reassign = ticket.Reassign(AgentId, "Test Agent", Now);

        Assert.False(reassign);
    }

    [Fact]
    public void Reassign_OpenTicket_ReturnsFalse()
    {
        var ticket = NewTicket();
        var reassign = ticket.Reassign(AgentId, "Test Agent", Now);

        Assert.False(reassign);
    }
}