using CertExpiry.Api.Auth;
using CertExpiry.Api.Data;
using CertExpiry.Api.Flags;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("flags.json", optional: true, reloadOnChange: true);

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddHttpContextAccessor();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=certexpiry.db"));
builder.Services.Configure<FeatureFlags>(builder.Configuration.GetSection("Flags"));
builder.Services.AddScoped<CurrentUserAccessor>();

var app = builder.Build();

// Sandbox only: rebuild and reseed the database on every start, so everyone has the
// same data. Tests (environment "Testing") set up their own in-memory database.
if (!app.Environment.IsEnvironment("Testing"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();
    SeedData.Apply(db, scope.ServiceProvider.GetRequiredService<TimeProvider>());
}

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/api/flags", (IOptionsSnapshot<FeatureFlags> flags) => Results.Ok(flags.Value));

// Dev-only list of seed users, for the user switcher in the web app.
app.MapGet("/api/dev/users", async (AppDbContext db, CancellationToken ct) =>
{
    var users = await db.Users.OrderBy(u => u.Id).ToListAsync(ct);
    return Results.Ok(users.Select(UserDto.From));
});

app.MapGet("/api/me", async (CurrentUserAccessor currentUser, CancellationToken ct) =>
{
    var user = await currentUser.GetAsync(ct);
    return user is null ? Results.Unauthorized() : Results.Ok(UserDto.From(user));
});

// Epic endpoints go below this line, each behind its feature flag:
//   E1  GET  /api/learner/certifications/expiring
//   E2  GET  /api/admin/certification-types   PUT /api/admin/certification-types/{id}/reminders
//   E3  reminder rules: a service with unit tests; no endpoint needed

app.Run();

public record UserDto(int Id, string Name, string Email, string Role, int? ManagerId, bool IsActive)
{
    public static UserDto From(User user) =>
        new(user.Id, user.Name, user.Email, user.Role.ToString(), user.ManagerId, user.IsActive);
}

// Lets the test project start the API with WebApplicationFactory<Program>.
public partial class Program { }
