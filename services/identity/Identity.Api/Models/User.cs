namespace Identity.Api.Models;

public enum UserRole { Customer, Agent, TeamLead, Admin }

public class User
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Email { get; init; }
    public required string FullName { get; set; }

    public UserRole Role { get; init; } = UserRole.Customer;

    public string PasswordHash { get; set; } = "";

    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
}