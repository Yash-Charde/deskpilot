using Microsoft.EntityFrameworkCore;
using Tickets.Api.Models;

namespace Tickets.Api.Data;

public class TicketsDbContext(DbContextOptions<TicketsDbContext> options) : DbContext(options)
{
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketEvent> TicketEvents => Set<TicketEvent>();

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<Ticket>())
        {
            if (entry.State == EntityState.Added)
                entry.Property(t => t.UpdatedAt).CurrentValue = entry.Entity.CreatedAt;
            else if (entry.State == EntityState.Modified)
                entry.Property(t => t.UpdatedAt).CurrentValue = DateTime.UtcNow;
        }

        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ticket>(ticket =>
        {
            ticket.Property(t => t.Title).HasMaxLength(120);
            ticket.Property(t => t.Description).HasMaxLength(4000);

            ticket.Property(t => t.Category).HasConversion<string>().HasMaxLength(20);

            ticket.Property(t => t.Status).HasConversion<string>().HasMaxLength(20).IsConcurrencyToken();
            ticket.Property(t => t.ClaimedById).IsConcurrencyToken();
            ticket.Property(t => t.ClaimedByName).HasMaxLength(100);
            ticket.Property(t => t.Reopen).HasConversion<string>().HasMaxLength(20).IsConcurrencyToken();
            ticket.Property(t => t.ReopenReason).HasMaxLength(500);
            ticket.Property(t => t.ReopenAnswer).HasMaxLength(500);

            ticket.HasIndex(t => t.CreatedAt);
            ticket.HasIndex(t => new { t.CustomerId, t.CreatedAt });
            ticket.HasIndex(t => new { t.Status, t.ResolvedAt });

            ticket.Property(t => t.ResolutionReason).HasConversion<string>().HasMaxLength(30);
            ticket.Property(t => t.ResolutionNote).HasMaxLength(500);

            ticket.HasOne<Ticket>().WithMany().HasForeignKey(t => t.ReferenceToId).OnDelete(DeleteBehavior.Restrict);

            ticket.HasIndex(t => t.ReferenceToId).IsUnique();

            ticket.Property(t => t.Number).ValueGeneratedOnAdd().UseIdentityAlwaysColumn();
            ticket.HasIndex(t => t.Number).IsUnique();
            ticket.Property(t => t.CustomerName).HasMaxLength(100);
        });

        modelBuilder.Entity<TicketEvent>(ticketEvent =>
        {
            ticketEvent.Property(e => e.Type).HasConversion<string>().HasMaxLength(20);
            ticketEvent.Property(e => e.UserName).HasMaxLength(100);
            ticketEvent.Property(e => e.Comment).HasMaxLength(500);
            ticketEvent.Property(e => e.AssignedToName).HasMaxLength(100);
            ticketEvent.HasIndex(e => new { e.TicketId, e.CreatedAt });
            ticketEvent.HasOne<Ticket>().WithMany().HasForeignKey(e => e.TicketId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}