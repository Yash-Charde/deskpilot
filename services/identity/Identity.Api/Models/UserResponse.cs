namespace Identity.Api.Models;

public record UserResponse(Guid Id, string Email, string FullName, UserRole Role);