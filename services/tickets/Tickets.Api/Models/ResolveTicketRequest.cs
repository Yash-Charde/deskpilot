using System.ComponentModel.DataAnnotations;

namespace Tickets.Api.Models;

public record ResolveTicketRequest(
    [Required] ResolutionReason? Reason,
    [MaxLength(500)] string? Note) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (Reason == ResolutionReason.Other && string.IsNullOrWhiteSpace(Note))
        {
            yield return new ValidationResult("Add a note when the reason is Other.", [nameof(Note)]);
        }
    }
}