using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tickets.Api.Auth;
using Tickets.Api.Data;
using Tickets.Api.Models;

namespace Tickets.IntegrationTests;

public class TicketApiTests(TicketsApiFactory factory) : IClassFixture<TicketsApiFactory>
{
    private static Ticket NewTicket(Guid? customerId = null) => new()
    {
        Title = "Test",
        Description = "Test",
        Category = TicketCategory.Technical,
        CustomerId = customerId ?? Guid.NewGuid(),
        CustomerName = "Test Customer",
        CreatedById = Guid.NewGuid()
    };

    private static Ticket ResolvedThreeDaysAgo()
    {
        var threeDaysAgo = DateTime.UtcNow.AddDays(-3);
        var ticket = NewTicket();
        ticket.Claim(Guid.NewGuid(), "Test Agent", threeDaysAgo);
        ticket.Resolve(ticket.ClaimedById!.Value, ResolutionReason.Solved, null, threeDaysAgo);
        return ticket;
    }

    [Fact]
    public async Task Claim_TenAgentsAtOnce_OnlyOneWins()
    {
        var id = await factory.SaveAsync(NewTicket());
        var agents = Enumerable.Range(0, 10).Select(_ => factory.ClientFor(Roles.Agent, Guid.NewGuid())).ToList();

        var responses = await Task.WhenAll(agents.Select(a => a.PostAsync($"/api/tickets/{id}/claim", null)));

        Assert.Equal(1, responses.Count(r => r.StatusCode == System.Net.HttpStatusCode.OK));
        Assert.Equal(9, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));
    }

    [Fact]
    public async Task Claim_SecondSaveLoses_AndLeavesNoHistory()
    {
        var id = await factory.SaveAsync(NewTicket());
        using var firstScope = factory.Services.CreateScope();
        using var secondScope = factory.Services.CreateScope();
        var firstDb = firstScope.ServiceProvider.GetRequiredService<TicketsDbContext>();
        var secondDb = secondScope.ServiceProvider.GetRequiredService<TicketsDbContext>();

        // Both read the ticket while it is still Open
        var firstCopy = await firstDb.Tickets.SingleAsync(t => t.Id == id);
        var secondCopy = await secondDb.Tickets.SingleAsync(t => t.Id == id);
        ClaimWithHistory(firstDb, firstCopy, "First");
        ClaimWithHistory(secondDb, secondCopy, "Second");

        await firstDb.SaveChangesAsync();
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => secondDb.SaveChangesAsync());

        // The loser's history row was undone together with its claim
        var claimed = Assert.Single(await factory.EventsAsync(id));
        Assert.Equal("First", claimed.UserName);
        Assert.Equal("First", (await factory.LoadAsync(id)).ClaimedByName);
    }

    private static void ClaimWithHistory(TicketsDbContext db, Ticket ticket, string agentName)
    {
        var agentId = Guid.NewGuid();
        ticket.Claim(agentId, agentName, DateTime.UtcNow);
        db.TicketEvents.Add(new TicketEvent
        {
            TicketId = ticket.Id,
            Type = TicketEventType.Claimed,
            UserId = agentId,
            UserName = agentName
        });
    }

    [Fact]
    public async Task TicketCloser_OldResolvedTicket_IsClosed()
    {
        var id = await factory.SaveAsync(ResolvedThreeDaysAgo());

        await factory.RunTicketCloserAsync();

        Assert.Equal(TicketStatus.Closed, (await factory.LoadAsync(id)).Status);
        var closed = Assert.Single(await factory.EventsAsync(id));
        Assert.Equal("System", closed.UserName);
    }

    [Fact]
    public async Task Assign_IdentityIsDown_Returns503AndChangesNothing()
    {
        var agentId = Guid.NewGuid();
        var ticket = NewTicket();
        ticket.Claim(agentId, "Test Agent", DateTime.UtcNow);
        var id = await factory.SaveAsync(ticket);
        var lead = factory.ClientFor(Roles.TeamLead, Guid.NewGuid());

        var response = await lead.PostAsJsonAsync($"/api/tickets/{id}/assign", new { agentId = Guid.NewGuid() });

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal(agentId, (await factory.LoadAsync(id)).ClaimedById);
        Assert.Empty(await factory.EventsAsync(id));
    }

    [Fact]
    public async Task TicketCloser_WaitingReopenRequest_StaysResolved()
    {
        var ticket = ResolvedThreeDaysAgo();
        var oneHourLater = ticket.ResolvedAt!.Value.AddHours(1);
        Assert.True(ticket.RequestReopen("Still broken", oneHourLater));
        var id = await factory.SaveAsync(ticket);

        await factory.RunTicketCloserAsync();

        Assert.Equal(TicketStatus.Resolved, (await factory.LoadAsync(id)).Status);
        Assert.Empty(await factory.EventsAsync(id));
    }

    [Fact]
    public async Task GetById_AnotherCustomersTicket_Returns404()
    {
        var ownerId = Guid.NewGuid();
        var id = await factory.SaveAsync(NewTicket(ownerId));
        var owner = factory.ClientFor(Roles.Customer, ownerId);
        var stranger = factory.ClientFor(Roles.Customer, Guid.NewGuid());

        var ownerResponse = await owner.GetAsync($"/api/tickets/{id}");
        var strangerResponse = await stranger.GetAsync($"/api/tickets/{id}");

        Assert.Equal(HttpStatusCode.OK, ownerResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, strangerResponse.StatusCode);
    }

    [Fact]
    public async Task Create_AsCustomer_SavesNameAndNumber()
    {   
        var customer = factory.ClientFor(Roles.Customer, Guid.NewGuid());

        var response = await customer.PostAsJsonAsync("/api/tickets", new
        {
            title = "Test",
            description = "Test",
            category = "Technical"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        var ticket = await factory.LoadAsync(body.GetProperty("id").GetGuid());
        
        Assert.Equal("Test Customer", ticket.CustomerName);
        Assert.True(ticket.Number > 0);
    }
}