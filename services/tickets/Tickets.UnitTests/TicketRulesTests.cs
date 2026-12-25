using Tickets.Api.Models;

namespace Tickets.UnitTests;

public class TicketRulesTests
{
    private static readonly DateTime Now = new(2026, 12, 24, 10, 0, 0, DateTimeKind.Utc);

    private static Ticket NewTicket() => new()
    {
        Title = "Test",
        Description = "Test",
        Category = TicketCategory.Technical,
        CustomerId = Guid.NewGuid(),
        CreatedById = Guid.NewGuid(),
    };

    [Fact]
    public void Start_OpenTicket_BecomesInProgress()
    {
        var ticket = NewTicket();

        var started = ticket.Start();

        Assert.True(started);
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
    }

    [Fact]
    public void Resolve_OpenTicket_SavesReasonNoteAndDate()
    {
        var ticket = NewTicket();

        var resolved = ticket.Resolve(ResolutionReason.Solved, "Reset password", Now);

        Assert.True(resolved);
        Assert.Equal(TicketStatus.Resolved, ticket.Status);
        Assert.Equal(ResolutionReason.Solved, ticket.ResolutionReason);
        Assert.Equal("Reset password", ticket.ResolutionNote);
        Assert.Equal(Now, ticket.ResolvedAt);
    }

    [Fact]
    public void Resolve_AlreadyResolved_KeepFirstReason()
    {
        var ticket = NewTicket();
        ticket.Resolve(ResolutionReason.Solved, null, Now);

        var resolvedAgain = ticket.Resolve(ResolutionReason.Duplicate, null, Now);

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
        var ticket = NewTicket();
        ticket.Resolve(ResolutionReason.Solved, null, Now);

        var undone = ticket.UndoResolve(Now.AddDays(daysLater));

        Assert.Equal(expected, undone);
    }

    [Fact]
    public void Start_ResolvedTicket_ReturnsFalse()
    {
        var ticket = NewTicket();
        ticket.Resolve(ResolutionReason.Solved, null, Now);

        var started = ticket.Start();

        Assert.False(started);
        Assert.Equal(TicketStatus.Resolved, ticket.Status);
    }

    [Fact]
    public void UndoResolve_ClearsReasonNoteAndDate()
    {
        var ticket = NewTicket();
        ticket.Resolve(ResolutionReason.Solved, "Test", Now);

        var undone = ticket.UndoResolve(Now.AddDays(1));

        Assert.True(undone);
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        Assert.Null(ticket.ResolutionReason);
        Assert.Null(ticket.ResolutionNote);
        Assert.Null(ticket.ResolvedAt);
    }
}