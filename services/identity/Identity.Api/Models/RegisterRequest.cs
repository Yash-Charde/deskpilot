using System.ComponentModel.DataAnnotations;

namespace Identity.Api.Models;

public record RegisterRequest(
    [Required, EmailAddress, MaxLength(254)] string Email,
    [Required, MaxLength(100)] string FullName,
    [Required, MinLength(12), MaxLength(128)] string Password
);