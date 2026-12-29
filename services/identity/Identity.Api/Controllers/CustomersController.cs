using Identity.Api.Data;
using Identity.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Controllers;

[ApiController]
[Route("api/customers")]
[Authorize(Roles = nameof(UserRole.Agent) + "," + nameof(UserRole.TeamLead) + "," + nameof(UserRole.Admin))]
public class CustomersController(UsersDbContext db) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var customer = await db.Users
            .AsNoTracking()
            .Where(u => u.Id == id && u.Role == UserRole.Customer)
            .Select(u => new UserResponse(u.Id, u.Email, u.FullName, u.Role))
            .FirstOrDefaultAsync(cancellationToken);

        return customer is null ? NotFound() : Ok(customer);
    }
}