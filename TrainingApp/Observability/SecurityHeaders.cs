namespace TrainingApp.Observability;

/// <summary>
/// Runtime security control: HTTP response headers that tell the browser to block
/// common attacks (clickjacking, MIME sniffing, loading scripts from other sites).
/// </summary>
public static class SecurityHeaders
{
    // style 'unsafe-inline' is needed only because some views still use style="..." attributes
    // (recorded in docs/TECH_DEBT_REGISTER.md). Scripts are NOT allowed inline.
    public const string ContentSecurityPolicy =
        "default-src 'self'; " +
        "style-src 'self' https://cdn.jsdelivr.net 'unsafe-inline'; " +
        "script-src 'self'; " +
        "img-src 'self' data:; " +
        "frame-ancestors 'none'; " +
        "base-uri 'self'; " +
        "form-action 'self'";

    public static void Apply(HttpResponse response)
    {
        var headers = response.Headers;
        headers["X-Content-Type-Options"] = "nosniff";
        headers["X-Frame-Options"] = "DENY";
        headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
        headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
        headers["Content-Security-Policy"] = ContentSecurityPolicy;
    }
}
