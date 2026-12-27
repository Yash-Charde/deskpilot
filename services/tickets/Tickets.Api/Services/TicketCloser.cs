using Microsoft.EntityFrameworkCore;
using Tickets.Api.Data;
using Tickets.Api.Models;

namespace Tickets.Api.Services;

public class TicketCloser(IServiceScopeFactory scopes, ILogger<TicketCloser> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));
        do
        {
            try
            {
                await CloseDueTicketsAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Closing resolved tickets failed");
            }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task CloseDueTicketsAsync(CancellationToken cancellationToken)
    {
        using var scope = scopes.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TicketsDbContext>();

        var now = DateTime.UtcNow;
        var cutoff = now - Ticket.ReopenWindow - Ticket.ReopenGrace;

        var tickets = await db.Tickets
            .Where(t => t.Status == TicketStatus.Resolved && t.ResolvedAt < cutoff && t.Reopen != ReopenState.Requested)
            .OrderBy(t => t.ResolvedAt)
            .Take(100)
            .ToListAsync(cancellationToken);

        foreach (var ticket in tickets)
        {
            if (!ticket.Close(now)) continue;

            db.TicketEvents.Add(new TicketEvent
            {
                TicketId = ticket.Id,
                Type = TicketEventType.Closed,
                UserId = Guid.Empty,
                UserName = "System"
            });
        }

        await db.SaveChangesAsync(cancellationToken);
    }

}