using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PIPECAD.Application.Common.Interfaces;

namespace PIPECAD.API.Auth;

/// <summary>
/// Development authentication handler that bypasses Azure AD.
/// Reads user email from X-Dev-User-Email header and authenticates as that user.
/// </summary>
public class DevAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "DevAuth";
    public const string HeaderName = "X-Dev-User-Email";
    
    private readonly IServiceProvider _serviceProvider;

    public DevAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IServiceProvider serviceProvider)
        : base(options, logger, encoder)
    {
        _serviceProvider = serviceProvider;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        // Check for the dev user email header
        if (!Request.Headers.TryGetValue(HeaderName, out var emailHeader))
        {
            return AuthenticateResult.Fail($"Missing {HeaderName} header");
        }

        var email = emailHeader.ToString();
        if (string.IsNullOrWhiteSpace(email))
        {
            return AuthenticateResult.Fail($"{HeaderName} header is empty");
        }

        // Get DbContext from service provider (scoped service)
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();

        // Find user by email
        var user = await context.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());

        if (user == null)
        {
            Logger.LogWarning("Dev auth: User not found for email {Email}", email);
            return AuthenticateResult.Fail($"User with email '{email}' not found. Run the seed script first.");
        }

        if (!user.IsActive)
        {
            return AuthenticateResult.Fail($"User '{email}' is deactivated");
        }

        // Create claims
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim("UserId", user.Id.ToString()),
            new Claim("Role", user.Role),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("IsSuperUser", user.IsSuperUser.ToString()),
            // Fake Azure AD Object ID for compatibility
            new Claim("http://schemas.microsoft.com/identity/claims/objectidentifier", $"dev-{user.Id}"),
            new Claim("oid", $"dev-{user.Id}")
        };

        var identity = new ClaimsIdentity(claims, SchemeName);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, SchemeName);

        Logger.LogInformation("Dev auth: Authenticated as {Email} with role {Role}", email, user.Role);

        return AuthenticateResult.Success(ticket);
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.StatusCode = 401;
        Response.Headers.Append("WWW-Authenticate", $"DevAuth realm=\"PIPECAD Dev\", header=\"{HeaderName}\"");
        return Task.CompletedTask;
    }
}

/// <summary>
/// Extension methods for dev auth registration
/// </summary>
public static class DevAuthExtensions
{
    public static AuthenticationBuilder AddDevAuth(this AuthenticationBuilder builder)
    {
        return builder.AddScheme<AuthenticationSchemeOptions, DevAuthHandler>(
            DevAuthHandler.SchemeName, 
            options => { });
    }
}
