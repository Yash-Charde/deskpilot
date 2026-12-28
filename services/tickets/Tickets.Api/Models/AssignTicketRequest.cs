using System.ComponentModel.DataAnnotations;

namespace Tickets.Api.Models;

public record AssignTicketRequest(
    [Required] Guid? AgentId,
    [MaxLength(500)] string? Comment
);