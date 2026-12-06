using Microsoft.AspNetCore.Http;
using TrainingApp.Observability;

namespace TrainingApp.Tests;

public class SecurityHeadersTests
{
    [Fact]
    public void Apply_AddsAllProtectiveHeaders()
    {
        var context = new DefaultHttpContext();

        SecurityHeaders.Apply(context.Response);

        Assert.Equal("nosniff", context.Response.Headers["X-Content-Type-Options"].ToString());
        Assert.Equal("DENY", context.Response.Headers["X-Frame-Options"].ToString());
        Assert.False(string.IsNullOrWhiteSpace(context.Response.Headers["Referrer-Policy"].ToString()));
        Assert.False(string.IsNullOrWhiteSpace(context.Response.Headers["Permissions-Policy"].ToString()));
    }

    [Fact]
    public void ContentSecurityPolicy_BlocksFramingAndInlineScripts()
    {
        var context = new DefaultHttpContext();

        SecurityHeaders.Apply(context.Response);
        string csp = context.Response.Headers["Content-Security-Policy"].ToString();

        Assert.Contains("frame-ancestors 'none'", csp);
        Assert.Contains("script-src 'self'", csp);
        Assert.DoesNotContain("script-src 'self' 'unsafe-inline'", csp);
    }
}
