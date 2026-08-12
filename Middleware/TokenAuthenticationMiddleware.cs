using Microsoft.Extensions.Options;
using UserManagementAPI.Options;

namespace UserManagementAPI.Middleware;

public sealed class TokenAuthenticationMiddleware
{
    private const string BearerPrefix = "Bearer ";

    private readonly RequestDelegate _next;
    private readonly ILogger<TokenAuthenticationMiddleware> _logger;
    private readonly string _expectedToken;

    public TokenAuthenticationMiddleware(
        RequestDelegate next,
        IOptions<AuthTokenOptions> options,
        ILogger<TokenAuthenticationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
        _expectedToken = string.IsNullOrWhiteSpace(options.Value.ApiToken)
            ? "techhive-secret-token"
            : options.Value.ApiToken;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (IsPublicEndpoint(context.Request.Path))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue("Authorization", out var authorizationHeader)
            || !IsValidBearerToken(authorizationHeader.ToString()))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;

            _logger.LogWarning(
                "HTTP {Method} {Path} responded {StatusCode}: invalid or missing token.",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode);

            await context.Response.WriteAsJsonAsync(new { error = "Unauthorized. A valid bearer token is required." });
            return;
        }

        await _next(context);
    }

    private static bool IsPublicEndpoint(PathString path)
    {
        return path.StartsWithSegments("/health");
    }

    private bool IsValidBearerToken(string? authorizationHeader)
    {
        if (string.IsNullOrWhiteSpace(authorizationHeader)
            || !authorizationHeader.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var token = authorizationHeader[BearerPrefix.Length..].Trim();
        return string.Equals(token, _expectedToken, StringComparison.Ordinal);
    }
}
