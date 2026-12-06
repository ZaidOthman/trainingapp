using System.Diagnostics;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrainingApp.Common;
using TrainingApp.Data;
using TrainingApp.Observability;
using TrainingApp.Services;

var builder = WebApplication.CreateBuilder(args);

// ---- 0. Logging: plain text for developers, JSON lines for containers (Logging__Format=json) ----
if (string.Equals(builder.Configuration["Logging:Format"], "json", StringComparison.OrdinalIgnoreCase))
{
    builder.Logging.ClearProviders();
    builder.Logging.AddJsonConsole();
}

// ---- 1. Database ----
string connectionString = builder.Configuration.GetConnectionString(AppConstants.ConnectionStringName)
    ?? throw new InvalidOperationException(
        $"Connection string '{AppConstants.ConnectionStringName}' is missing in appsettings.json.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString, sql =>
    {
        sql.EnableRetryOnFailure();   // retry on short network/database hiccups
        sql.CommandTimeout(30);       // seconds
    }));

// ---- 2. MVC (every POST form must carry an anti-forgery token) ----
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

// ---- 3. Cookie authentication ----
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.Name = "TrainingApp.Auth";
        options.Cookie.HttpOnly = true;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(AppConstants.SessionMinutes);
        options.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();

// ---- 4. Service layer (interface -> class) ----
builder.Services.AddScoped<IPasswordService, PasswordService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ISidebarService, SidebarService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

// ---- 4b. Observability (one shared object that counts requests) ----
builder.Services.AddSingleton<RequestMetrics>();

var app = builder.Build();

// ---- 5. Create/update the database and add starter data ----
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var passwords = scope.ServiceProvider.GetRequiredService<IPasswordService>();

    if (db.Database.IsRelational())
    {
        if (!db.Database.GetMigrations().Any())
        {
            throw new InvalidOperationException(
                "No EF Core migration found. Inside the TrainingApp folder run:  dotnet ef migrations add InitialCreate  - then start the app again.");
        }

        await db.Database.MigrateAsync();
    }
    else
    {
        // In-memory database (automated tests only): there are no migrations to apply.
        await db.Database.EnsureCreatedAsync();
    }

    await DbSeeder.SeedAsync(db, passwords);
}

// ---- 6. Request pipeline (order matters) ----

// 6a. Security headers on every response.
app.Use(async (context, next) =>
{
    SecurityHeaders.Apply(context.Response);
    await next();
});

// 6b. Measure every request (SLIs). Placed before the error handler so a handled crash counts as 500.
var metrics = app.Services.GetRequiredService<RequestMetrics>();
app.Use(async (context, next) =>
{
    var stopwatch = Stopwatch.StartNew();
    int status = 500;
    try
    {
        await next();
        status = context.Response.StatusCode;
    }
    finally
    {
        stopwatch.Stop();
        metrics.Record(status, stopwatch.Elapsed.TotalMilliseconds);
    }
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();   // who are you?
app.UseAuthorization();    // are you allowed?

// ---- 7. Operational endpoints (documented in docs/openapi.json) ----

// Liveness: "the process is running". Used by Docker HEALTHCHECK.
app.MapGet("/health/live", () => Results.Ok(new { status = "live" }));

// Readiness: "the process can reach its database". Returns 503 when it cannot.
app.MapGet("/health/ready", async Task<IResult> (AppDbContext db) =>
{
    try
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(3));
        bool canConnect = await db.Database.CanConnectAsync(timeout.Token);
        if (canConnect)
        {
            return Results.Ok(new { status = "ready", database = "up" });
        }
    }
    catch (Exception)
    {
        // any failure below means "not ready"
    }

    return Results.Json(new { status = "not ready", database = "down" }, statusCode: 503);
});

// SLIs measured since the app started, next to the SLO targets.
app.MapGet("/metrics", (RequestMetrics requestMetrics) =>
{
    var snapshot = requestMetrics.GetSnapshot();
    return Results.Json(new
    {
        totalRequests = snapshot.TotalRequests,
        serverErrors = snapshot.ServerErrors,
        availabilityPercent = Math.Round(snapshot.AvailabilityPercent, 3),
        p95LatencyMs = Math.Round(snapshot.P95LatencyMs, 2),
        sampleCount = snapshot.SampleCount,
        slo = new
        {
            availabilityTargetPercent = AppConstants.SloAvailabilityPercent,
            p95TargetMs = AppConstants.SloP95LatencyMs,
            availabilityMet = snapshot.AvailabilityPercent >= AppConstants.SloAvailabilityPercent,
            latencyMet = snapshot.P95LatencyMs <= AppConstants.SloP95LatencyMs
        }
    });
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

// Makes the Program class visible to the integration tests (WebApplicationFactory<Program>).
public partial class Program { }
