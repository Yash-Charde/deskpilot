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
        CreatedById = Guid.NewGuid(),
    };

    private static Ticket ClaimedTicket()
    {
        var ticket = NewTicket();
        ticket.Claim(AgentId, "Test Agent", Now);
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

    [Theory]
    [InlineData(0, true)]
    [InlineData(6, true)]
    [InlineData(7, true)]
    [InlineData(8, false)]
    public void UndoResolve_IsAllowedForSevenDays(int daysLater, bool expected)
    {
        var ticket = ClaimedTicket();
        ticket.Resolve(AgentId, ResolutionReason.Solved, null, Now);

        var undone = ticket.UndoResolve(Now.AddDays(daysLater));

        Assert.Equal(expected, undone);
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
    public void UndoResolve_ClearsReasonNoteAndDate()
    {
        var ticket = ClaimedTicket();
        ticket.Resolve(AgentId, ResolutionReason.Solved, "Test", Now);

        var undone = ticket.UndoResolve(Now.AddDays(1));

        Assert.True(undone);
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        Assert.Null(ticket.ResolutionReason);
        Assert.Null(ticket.ResolutionNote);
        Assert.Null(ticket.ResolvedAt);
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
}