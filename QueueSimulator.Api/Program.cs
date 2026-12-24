using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using QueueSimulator.Api;
using QueueSimulator.Core;
using QueueSimulator.Core.Simulation;

// Starts the web server (pages + API) on http://localhost:5100.
var builder = WebApplication.CreateBuilder(args);

// Send enums as text ("MM1", "Poisson") instead of numbers.
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

// The calculator and the simulator (one shared copy of each).
builder.Services.AddSingleton<ConfigurationValidator>();
builder.Services.AddSingleton<QueueCalculator>();
builder.Services.AddSingleton<SimulationEngine>();

// Allow the pages to call the API while developing on another port.
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy.WithOrigins("http://localhost:5101").AllowAnyHeader().AllowAnyMethod());
});

// Requests are small; refuse very large ones.
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 65536;
    options.AddServerHeader = false;
});

// At most 300 requests a minute from one address, so nobody can keep the server busy.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("api", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "local",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 300, Window = TimeSpan.FromMinutes(1) }));
});

var app = builder.Build();

app.UseSecurityHeaders();
if (app.Environment.IsDevelopment())
{
    app.UseCors();
}
app.UseRateLimiter();
app.UseBlazorFrameworkFiles();
app.UseStaticFiles();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapQueueEndpoints();

// Any other address shows the app (the page router handles it).
app.MapFallbackToFile("index.html");

app.Run();

// Lets the tests start the app.
public partial class Program
{
}
