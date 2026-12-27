using System.ComponentModel.DataAnnotations;

namespace Identity.Api.Models;

public record CreateStaffRequest(
    [Required, EmailAddress, MaxLength(254)] string Email,
    [Required, MaxLength(100)] string FullName,
    [Required, MinLength(12), MaxLength(128)] string Password,

    [Required, AllowedValues(UserRole.Agent, UserRole.TeamLead,
        ErrorMessage = "Role must be Agent or TeamLead.")] UserRole? Role
);