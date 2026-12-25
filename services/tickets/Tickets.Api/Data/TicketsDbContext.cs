using Microsoft.EntityFrameworkCore;
using Tickets.Api.Models;

namespace Tickets.Api.Data;

public class TicketsDbContext(DbContextOptions<TicketsDbContext> options) : DbContext(options)
{
    public DbSet<Ticket> Tickets => Set<Ticket>();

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
            ticket.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);

            ticket.HasIndex(t => t.CreatedAt);
            ticket.HasIndex(t => new { t.CustomerId, t.CreatedAt });

            ticket.Property(t => t.ResolutionReason).HasConversion<string>().HasMaxLength(30);
            ticket.Property(t => t.ResolutionNote).HasMaxLength(500);

            ticket.HasOne<Ticket>().WithMany().HasForeignKey(t => t.ReferenceToId).OnDelete(DeleteBehavior.Restrict);

            ticket.HasIndex(t => t.ReferenceToId).IsUnique();
        });
    }
}