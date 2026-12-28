using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Tickets.Api.Data;
using Tickets.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().AddJsonOptions(o => 
    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// turn on the health check feature
builder.Services.AddHealthChecks();

// one DbContext per request, using PostgreSQL
builder.Services.AddDbContext<TicketsDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("TicketsDb")));

builder.Services.AddHostedService<TicketCloser>();

builder.Services.AddHttpClient<IdentityClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:Identity"]
        ?? throw new InvalidOperationException("Services:Identity is missing."));
    client.Timeout = TimeSpan.FromSeconds(5);
});

var jwtKey = builder.Configuration["Jwt:Key"] ?? "";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;   // keep the short names "sub" and "role"
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            RoleClaimType = "role",
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

var app = builder.Build();

if (jwtKey.Length < 32)
    throw new InvalidOperationException("Jwt:Key must have at least 32 characters.");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// GET /health answers "Healthy" while the app is working
app.MapHealthChecks("/health");

app.Run();
