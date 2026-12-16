using LeaveManager.Api.Data;
using LeaveManager.Api.Features.SystemStatus;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<LeaveManagerDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("LeaveManager")));
builder.Services.AddProblemDetails();

// The Blazor client is a separate WebAssembly app (docs/architecture.md, Communication rules):
// only the origins configured here may call the API from a browser.
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(allowedOrigins).WithMethods("GET")));

var app = builder.Build();

// Unexpected exceptions become a generic ProblemDetails: no message, stack trace or type name.
app.UseExceptionHandler();
app.UseCors();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<LeaveManagerDbContext>().Database.Migrate();
}

app.MapSystemStatus();

app.Run();

/// <summary>Entry point, public for <c>WebApplicationFactory</c> in the integration tests.</summary>
public partial class Program;
