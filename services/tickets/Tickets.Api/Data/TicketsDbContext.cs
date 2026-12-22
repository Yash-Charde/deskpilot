using Microsoft.EntityFrameworkCore;
using Tickets.Api.Models;

namespace Tickets.Api.Data;

public class TicketsDbContext(DbContextOptions<TicketsDbContext> options) : DbContext(options)
{
    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ticket>(ticket =>
        {
            ticket.Property(t => t.Title).HasMaxLength(120);
            ticket.Property(t => t.Description).HasMaxLength(4000);

            ticket.Property(t => t.Category).HasConversion<string>().HasMaxLength(20);
            ticket.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);

            ticket.HasIndex(t => t.CreatedAt);
        });
    }
}