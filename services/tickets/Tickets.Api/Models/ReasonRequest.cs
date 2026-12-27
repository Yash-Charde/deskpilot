using System.ComponentModel.DataAnnotations;

namespace Tickets.Api.Models;

public record ReasonRequest([Required, MaxLength(500)] string Reason);