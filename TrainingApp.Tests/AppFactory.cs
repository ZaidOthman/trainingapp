using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TrainingApp.Data;

namespace TrainingApp.Tests;

/// <summary>
/// Starts the REAL application inside the test process, but with an in-memory database
/// instead of SQL Server. Used by the integration, accessibility and performance tests.
/// </summary>
public class AppFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = "integration-" + Guid.NewGuid();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase(_databaseName));
        });
    }

    /// <summary>A client that does not follow redirects, so tests can see the 302 itself.</summary>
    public HttpClient CreateBrowserLikeClient() =>
        CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

    /// <summary>Signs in through the real login form (including the anti-forgery token).</summary>
    public static async Task<HttpResponseMessage> LoginAsync(HttpClient client, string username, string password)
    {
        string html = await client.GetStringAsync("/Account/Login");
        var match = Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        Assert.True(match.Success, "The login page did not contain an anti-forgery token.");

        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Username"] = username,
            ["Password"] = password,
            ["__RequestVerificationToken"] = match.Groups[1].Value
        });

        return await client.PostAsync("/Account/Login", form);
    }
}
