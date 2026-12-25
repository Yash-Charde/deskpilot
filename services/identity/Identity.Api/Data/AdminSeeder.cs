using Identity.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Data;

public static class AdminSeeder
{
    public static async Task RunAsync(WebApplication app)
    {
        var email = app.Configuration["Admin:Email"];
        var password = app.Configuration["Admin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;

        if (password.Length < 12)
            throw new InvalidOperationException("ADMIN_PASSWORD must have at least 12 characters.");

        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<UsersDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        if (await db.Users.AnyAsync(u => u.Role == UserRole.Admin)) return;

        var admin = new User
        {
            Email = email.Trim().ToLowerInvariant(),
            FullName = "Administrator",
            Role = UserRole.Admin
        };
        admin.PasswordHash = hasher.HashPassword(admin, password);

        db.Users.Add(admin);
        await db.SaveChangesAsync();
    }
}