using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Tickets.Api.Data;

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

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

// GET /health answers "Healthy" while the app is working
app.MapHealthChecks("/health");

app.Run();
