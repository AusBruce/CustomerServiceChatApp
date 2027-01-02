using System.Globalization;
using System.Security.Claims;
using System.Text.Json.Serialization;
using CustomerServiceChat.Modules.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace CustomerServiceChat.Web;

internal static class PortalAuthentication
{
    private const string Scheme = "Portal";
    private const string Stamp = "stamp";

    internal static void AddPortalAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(Scheme).AddCookie(Scheme, options =>
        {
            options.Cookie.Name = "__Host-Portal";
            options.Cookie.Path = "/";
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Lax;
            options.SlidingExpiration = false;
            options.Events.OnValidatePrincipal = Validate;
            options.Events.OnRedirectToLogin = context => SafeProblems.Write(context.HttpContext, 401);
            options.Events.OnRedirectToAccessDenied = context => SafeProblems.Write(context.HttpContext, 403);
        });
        services.AddOptions<CookieAuthenticationOptions>(Scheme)
            .Configure<TimeProvider>((options, clock) => options.TimeProvider = clock);
        services.AddAuthorization();
        services.AddControllers().AddJsonOptions(options =>
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter<BusinessRole>()));
    }

    internal static async Task SignIn(HttpContext context, SessionTicket ticket)
    {
        var principal = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, ticket.UserId.ToString(CultureInfo.InvariantCulture)),
            new Claim(ClaimTypes.Sid, ticket.SessionId.ToString("D")),
            new Claim(ClaimTypes.Role, ticket.Role.ToString())
        }, Scheme));
        var properties = new AuthenticationProperties
        {
            ExpiresUtc = ticket.TicketExpiresAt, AllowRefresh = false, IsPersistent = false
        };
        properties.Items[Stamp] = ticket.SecurityStamp;
        await context.SignInAsync(Scheme, principal, properties);
        context.User = principal;
        PortalSecurity.Refresh(context);
    }

    private static async Task Validate(CookieValidatePrincipalContext context)
    {
        var principal = context.Principal;
        if (int.TryParse(principal?.FindFirstValue(ClaimTypes.NameIdentifier), out int userId) &&
            Guid.TryParseExact(principal?.FindFirstValue(ClaimTypes.Sid), "D", out var sessionId) &&
            Enum.TryParse<BusinessRole>(principal?.FindFirstValue(ClaimTypes.Role), out var role) &&
            context.Properties.Items.TryGetValue(Stamp, out var stamp) && stamp != null &&
            context.Properties.ExpiresUtc is { } expiry)
        {
            var proof = new SessionTicket(userId, sessionId, role, stamp, expiry.UtcDateTime);
            var validator = context.HttpContext.RequestServices.GetRequiredService<ISessionValidator>();
            var view = await validator.ValidateAsync(proof, context.HttpContext.RequestAborted);
            if (view != null)
            {
                context.HttpContext.Features.Set(new LoginGrant(proof, view));
                return;
            }
        }
        context.RejectPrincipal();
    }
}
