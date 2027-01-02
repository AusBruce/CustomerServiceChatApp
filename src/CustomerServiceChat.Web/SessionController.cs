using Microsoft.AspNetCore.Http.Features;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CustomerServiceChat.Modules.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CustomerServiceChat.Web;

[ApiController]
[Route("api/v1/auth")]
public sealed class SessionController(IPortalSessions sessions) : ControllerBase
{
    [JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
    public sealed class Login
    {
        [Required] public required string Email { get; init; }
        [Required] public required string Password { get; init; }
    }

    [HttpPost("login/customer")]
    public Task<IActionResult> Customer(Login input, CancellationToken cancellationToken) =>
        Authenticate(input, false, cancellationToken);

    [HttpPost("login/staff")]
    public Task<IActionResult> Staff(Login input, CancellationToken cancellationToken) =>
        Authenticate(input, true, cancellationToken);

    private async Task<IActionResult> Authenticate(Login input, bool staffPortal, CancellationToken cancellationToken)
    {
        var grant = await sessions.LoginAsync(input.Email, input.Password, staffPortal, cancellationToken);
        if (grant == null) return Unauthorized();
        await PortalAuthentication.SignIn(HttpContext, grant.Ticket);
        return Ok(grant.View);
    }

    [Authorize]
    [HttpGet("session")]
    public IActionResult Session() => Ok(HttpContext.Features.GetRequiredFeature<LoginGrant>().View);

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var ticket = HttpContext.Features.GetRequiredFeature<LoginGrant>().Ticket;
        if (!await sessions.RevokeAsync(ticket, cancellationToken)) return Unauthorized();
        await HttpContext.SignOutAsync();
        var clear = new CookieOptions { Secure = true, Path = "/", SameSite = SameSiteMode.Strict };
        Response.Cookies.Delete(PortalSecurity.RequestCookie, clear);
        clear.HttpOnly = true;
        Response.Cookies.Delete(PortalSecurity.SecretCookie, clear);
        return NoContent();
    }
}
