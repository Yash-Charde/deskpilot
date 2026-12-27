using System.ComponentModel.DataAnnotations;

namespace Tickets.Api.Models;

public record UnclaimTicketRequest([MaxLength(500)] string? Comment);