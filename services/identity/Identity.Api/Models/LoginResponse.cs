namespace Identity.Api.Models;

public record LoginResponse(string Token, DateTime ExpiresAt, UserResponse User);