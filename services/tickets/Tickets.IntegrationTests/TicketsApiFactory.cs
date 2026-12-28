using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Testcontainers.PostgreSql;
using Tickets.Api.Data;
using Tickets.Api.Models;
using Tickets.Api.Services;

namespace Tickets.IntegrationTests;

public class TicketsApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string JwtKey = "integration-tests-only-key-0123456789";

    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:18").Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:TicketsDb", _postgres.GetConnectionString());
        builder.UseSetting("Jwt:Key", JwtKey);
        builder.UseSetting("Services:Identity", "http://identity.test/");

        builder.ConfigureTestServices(services =>
        {
            services.Remove(services.Single(s => s.ImplementationType == typeof(TicketCloser)));

            services.AddHttpClient<IdentityClient>()
                .ConfigurePrimaryHttpMessageHandler(() => new IdentityIsDownHandler());
        });
    }

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();

        using var scope = Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<TicketsDbContext>().Database.MigrateAsync();
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await _postgres.DisposeAsync();
    }

    public HttpClient ClientFor(string role, Guid userId)
    {
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = "deskpilot-identity",
            Audience = "deskpilot",
            Expires = DateTime.UtcNow.AddMinutes(5),
            Subject = new ClaimsIdentity(new List<Claim>
            {
                new("sub", userId.ToString()),
                new("name", $"Test {role}"),
                new("role", role)
            }),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtKey)), SecurityAlgorithms.HmacSha256
            )
        });

        var Client = CreateClient();
        Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return Client;
    }

    public async Task<Guid> SaveAsync(Ticket ticket)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TicketsDbContext>();
        db.Tickets.Add(ticket);
        await db.SaveChangesAsync();
        return ticket.Id;
    }

    public async Task<Ticket> LoadAsync(Guid id)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TicketsDbContext>();
        return await db.Tickets.AsNoTracking().SingleAsync(t => t.Id == id);
    }

    public async Task<List<TicketEvent>> EventsAsync(Guid ticketId)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TicketsDbContext>();
        return await db.TicketEvents.AsNoTracking().Where(e => e.TicketId == ticketId).ToListAsync();
    }

    public Task RunTicketCloserAsync() =>
        ActivatorUtilities.CreateInstance<TicketCloser>(Services).CloseDueTicketsAsync(CancellationToken.None);

    private class IdentityIsDownHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            throw new HttpRequestException("Identity is switched off in this test.");
    }
}