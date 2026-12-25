using Identity.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Data;

public class UsersDbContext(DbContextOptions<UsersDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(user =>
        {
            user.Property(u => u.Email).HasMaxLength(254);
            user.HasIndex(u => u.Email).IsUnique();

            user.Property(u => u.FullName).HasMaxLength(100);
            user.Property(u => u.PasswordHash).HasMaxLength(200);

            user.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
        });
    }
}