using Identity.Api.Data;
using Identity.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Controllers;

[ApiController]
[Route("api/agents")]
[Authorize]
public class AgentsController(UsersDbContext db, IPasswordHasher<User> passwordHasher) : ControllerBase
{
    [Authorize(Roles = nameof(UserRole.TeamLead) + "," + nameof(UserRole.Admin))]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var staff = await db.Users
            .AsNoTracking()
            .Where(u => u.Role == UserRole.Agent)
            .OrderBy(u => u.FullName)
            .Select(u => new UserResponse(u.Id, u.Email, u.FullName, u.Role))
            .ToListAsync(cancellationToken);
        
        return Ok(staff);
    }

    [Authorize(Roles = nameof(UserRole.TeamLead) + "," + nameof(UserRole.Admin))]
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var agent = await db.Users
            .AsNoTracking()
            .Where(u => u.Id == id && u.Role == UserRole.Agent)
            .Select(u => new UserResponse(u.Id, u.Email, u.FullName, u.Role))
            .FirstOrDefaultAsync(cancellationToken);

        return agent is null ? NotFound() : Ok(agent);
    }

    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPost]
    public async Task<ActionResult<UserResponse>> CreateAgent(CreateStaffRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await db.Users.AnyAsync(u => u.Email == email, cancellationToken))
            return Problem(statusCode: 409, title: "An account with this email already exists.");
        
        var user = new User { Email = email, FullName = request.FullName.Trim(), Role = request.Role!.Value };

        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        return StatusCode(201, new UserResponse(user.Id, user.Email, user.FullName, user.Role));
    }
}