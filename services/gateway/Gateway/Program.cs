using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Read the routes and clusters from appsettings.json
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddHealthChecks();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;   // 429 = Too Many Requests

    // Every client: at most 200 requests a minute
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(
        context => PerMinute(context, 200));

    // Login and sign-up: only 10 a minute, to slow down password guessing
    options.AddPolicy("auth", context => PerMinute(context, 10));
});

var app = builder.Build();

app.UseRateLimiter();              // check the limits first
app.MapReverseProxy();             // then pass the request on
app.MapHealthChecks("/health");

app.Run();

// Counts requests separately for each client address
static RateLimitPartition<string> PerMinute(HttpContext context, int limit) =>
    RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = limit,
            Window = TimeSpan.FromMinutes(1)
        });