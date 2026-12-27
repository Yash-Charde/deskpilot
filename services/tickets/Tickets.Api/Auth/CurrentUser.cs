using System.Security.Claims;

namespace Tickets.Api.Auth;

public static class Roles
{
    public const string Agent = "Agent";
    public const string TeamLead = "TeamLead";
    public const string Admin = "Admin";
    public const string Customer = "Customer";
    
    public const string Staff = Agent + "," + TeamLead + "," + Admin;
    public const string CanClaim = Agent + "," + Admin;
    public const string Managers = TeamLead + "," + Admin;
}

public static class CurrentUser
{
    public static Guid GetUserId(this ClaimsPrincipal user) =>
        Guid.Parse(user.FindFirstValue("sub")!);

    public static bool IsStaff(this ClaimsPrincipal user) =>
        user.IsInRole(Roles.Agent) || user.IsInRole(Roles.TeamLead) || user.IsInRole(Roles.Admin);

    public static string GetUserName(this ClaimsPrincipal user) =>
        user.FindFirstValue("name") ?? "Unknown";

    public static bool IsManager(this ClaimsPrincipal user) =>
        user.IsInRole(Roles.TeamLead) || user.IsInRole(Roles.Admin);
}