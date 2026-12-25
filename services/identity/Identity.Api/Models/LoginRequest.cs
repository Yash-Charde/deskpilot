using System.ComponentModel.DataAnnotations;

namespace Identity.Api.Models;

public record LoginRequest([Required] string Email, [Required] string Password);