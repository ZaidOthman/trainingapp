using System.Text.RegularExpressions;

namespace TrainingApp.Tests;

/// <summary>
/// Automated accessibility checks (basic WCAG items that can be tested from the HTML):
/// page language, page title, landmarks, skip link, and a label for every form field.
/// They do not replace a manual keyboard and screen-reader check (see docs/TEST_STRATEGY.md).
/// </summary>
public class AccessibilityTests : IClassFixture<AppFactory>
{
    private readonly AppFactory _factory;

    public AccessibilityTests(AppFactory factory)
    {
        _factory = factory;
    }

    private static void AssertBasicAccessibility(string html)
    {
        Assert.Matches("<html[^>]*lang=\"[a-z]{2}", html);
        Assert.Matches("<title>[^<]+</title>", html);
        Assert.Contains("<main", html);
        Assert.Contains("href=\"#main\"", html);   // skip link
        Assert.Contains("id=\"main\"", html);      // skip link target

        // Every <img> must have an alt attribute.
        foreach (Match image in Regex.Matches(html, "<img[^>]*>"))
        {
            Assert.Contains("alt=", image.Value);
        }

        // Every visible form field must have a matching <label for="...">.
        foreach (Match input in Regex.Matches(html, "<input[^>]*>"))
        {
            if (input.Value.Contains("type=\"hidden\""))
            {
                continue;
            }

            Match id = Regex.Match(input.Value, "id=\"([^\"]+)\"");
            Assert.True(id.Success, "A form field has no id: " + input.Value);
            Assert.Contains($"for=\"{id.Groups[1].Value}\"", html);
        }
    }

    [Fact]
    public async Task LoginPage_MeetsBasicAccessibilityChecks()
    {
        string html = await _factory.CreateBrowserLikeClient().GetStringAsync("/Account/Login");

        AssertBasicAccessibility(html);
    }

    [Fact]
    public async Task Dashboard_MeetsBasicAccessibilityChecks_AndMenuIsLabelled()
    {
        var client = _factory.CreateBrowserLikeClient();
        await AppFactory.LoginAsync(client, "admin", "Admin@123");

        string html = await client.GetStringAsync("/");

        AssertBasicAccessibility(html);
        Assert.Contains("<nav", html);
        Assert.Contains("aria-label=\"Main menu\"", html);
    }

    [Fact]
    public async Task ProductsPage_MeetsBasicAccessibilityChecks()
    {
        var client = _factory.CreateBrowserLikeClient();
        await AppFactory.LoginAsync(client, "admin", "Admin@123");

        string html = await client.GetStringAsync("/Products");

        AssertBasicAccessibility(html);
    }
}
