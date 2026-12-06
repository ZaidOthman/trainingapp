using System.Net;
using System.Text.Json;

namespace TrainingApp.Tests;

/// <summary>Integration tests: real HTTP requests against the real application pipeline.</summary>
public class IntegrationTests : IClassFixture<AppFactory>
{
    private readonly AppFactory _factory;

    public IntegrationTests(AppFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task HealthLive_Returns200()
    {
        var response = await _factory.CreateBrowserLikeClient().GetAsync("/health/live");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task HealthReady_Returns200_WhenDatabaseIsReachable()
    {
        var response = await _factory.CreateBrowserLikeClient().GetAsync("/health/ready");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Metrics_ReportsSlisAndSloTargets()
    {
        var client = _factory.CreateBrowserLikeClient();
        await client.GetAsync("/health/live");

        string json = await client.GetStringAsync("/metrics");
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;

        Assert.True(root.GetProperty("totalRequests").GetInt64() >= 1);
        Assert.True(root.GetProperty("availabilityPercent").GetDouble() > 0);
        Assert.True(root.GetProperty("slo").GetProperty("p95TargetMs").GetDouble() > 0);
    }

    [Fact]
    public async Task Dashboard_WhenSignedOut_RedirectsToLogin()
    {
        var response = await _factory.CreateBrowserLikeClient().GetAsync("/");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Account/Login", response.Headers.Location?.ToString());
    }

    [Fact]
    public async Task EveryResponse_CarriesSecurityHeaders()
    {
        var response = await _factory.CreateBrowserLikeClient().GetAsync("/Account/Login");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.Contains("X-Content-Type-Options"));
        Assert.True(response.Headers.Contains("X-Frame-Options"));
        Assert.True(response.Headers.Contains("Content-Security-Policy"));
    }

    [Fact]
    public async Task Login_WithCorrectPassword_ReachesDashboard()
    {
        var client = _factory.CreateBrowserLikeClient();

        var login = await AppFactory.LoginAsync(client, "admin", "Admin@123");
        Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);

        string dashboard = await client.GetStringAsync("/");
        Assert.Contains("Dashboard", dashboard);
        Assert.Contains("Products", dashboard);
    }

    [Fact]
    public async Task Login_WithWrongPassword_ShowsErrorAndStaysOnLogin()
    {
        var client = _factory.CreateBrowserLikeClient();

        var login = await AppFactory.LoginAsync(client, "admin", "wrong-password");
        string body = await login.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        Assert.Contains("Invalid username or password", body);
    }

    [Fact]
    public async Task Staff_CannotOpenUsersPage()
    {
        var client = _factory.CreateBrowserLikeClient();
        await AppFactory.LoginAsync(client, "staff", "Staff@123");

        var response = await client.GetAsync("/Users");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("AccessDenied", response.Headers.Location?.ToString());
    }

    [Fact]
    public async Task Admin_CanOpenUsersPage()
    {
        var client = _factory.CreateBrowserLikeClient();
        await AppFactory.LoginAsync(client, "admin", "Admin@123");

        var response = await client.GetAsync("/Users");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
