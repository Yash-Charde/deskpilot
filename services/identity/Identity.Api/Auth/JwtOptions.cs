using System.ComponentModel.DataAnnotations;

namespace Identity.Api.Auth;

public class JwtOptions
{
    [Required, MinLength(32)] public string Key { get; init; } = "";
    [Required] public string Issuer { get; init; } = "";
    [Required] public string Audience { get; init; } = "";
    [Range(1, 1440)] public int ExpiryMinutes { get; init; } = 60;
}