using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using CustomerServiceChat.IntegrationTests.Persistence;
using CustomerServiceChat.Modules.Conversations;
using CustomerServiceChat.Modules.Identity;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using CustomerServiceChat.Sql.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using static System.Net.HttpStatusCode;

namespace CustomerServiceChat.IntegrationTests.Identity;

[Collection(nameof(SupportSqlFixture))]
public sealed class PortalSessionTests(SupportSqlFixture sql) : IDisposable
{
    private readonly PortalKeys keys = new();
    private readonly PortalClock clock = new();
    private readonly string password = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    private PortalHost NewHost() => new(keys, clock, sql.ConnectionString);
    public void Dispose() => keys.Dispose();

    private async Task<ApplicationUser> Insert(PortalHost host, BusinessRole role,
        AccountState state = AccountState.Active)
    {
        using var scope = host.Services.CreateScope();
        var accounts = scope.ServiceProvider.GetRequiredService<AccountProvisioning>();
        var account = accounts.NewUser("Synthetic", "Account", Guid.NewGuid().ToString("N") + "@example.invalid",
            password, role);
        account.AccountState = state;
        await using var db = sql.Open();
        db.Users.Add(account);
        await db.SaveChangesAsync();
        return account;
    }

    private object Credentials(ApplicationUser user) => new { email = " " + user.Email!.ToUpperInvariant() + " ", password };
    private static string PathFor(ApplicationUser user) =>
        user.BusinessRole == BusinessRole.Customer ? "login/customer" : "login/staff";

    private async Task<HttpResponseMessage> SignIn(PortalBrowser client, ApplicationUser user)
    {
        using var bootstrap = await client.Bootstrap();
        var previous = client.Cookies[PortalBrowser.Token];
        var result = await client.Send(PathFor(user), OK, Credentials(user));
        Assert.True(client.Cookies[PortalBrowser.Token] != previous);
        Assert.True(client.Cookies.ContainsKey(PortalBrowser.Auth));
        return result;
    }

    private async Task<UserSession[]> Rows(int id)
    {
        await using var db = sql.Open();
        return await db.Sessions.Where(s => s.UserId == id).OrderBy(s => s.IssuedAt).ToArrayAsync();
    }

    [Theory]
    [InlineData(BusinessRole.Customer)]
    [InlineData(BusinessRole.Agent)]
    [InlineData(BusinessRole.Admin)]
    public async Task EnforcesPortalTicketSessionAndIdleClocksWithoutPassiveExtension(BusinessRole role)
    {
        using var host = NewHost();
        using var client = new PortalBrowser(host);
        var user = await Insert(host, role);
        var issued = clock.Now.UtcDateTime;
        var staff = role != BusinessRole.Customer;
        var absolute = staff ? issued.AddHours(8) : issued.AddDays(7);
        using var login = await SignIn(client, user);
        var cookie = PortalBrowser.SetCookies(login).Single(c => c.Name == PortalBrowser.Auth);
        Assert.True(cookie.HttpOnly && cookie.Secure);
        Assert.Equal(Microsoft.Net.Http.Headers.SameSiteMode.Lax, cookie.SameSite);
        Assert.False(cookie.Domain.HasValue);
        Assert.Equal("/", cookie.Path.ToString());
        Assert.Null(cookie.Expires);
        Assert.True(!cookie.Value.ToString().Contains(user.SecurityStamp!));

        var text = await login.Content.ReadAsStringAsync();
        var view = JsonSerializer.Deserialize<JsonElement>(text);
        Assert.Equal(new[] { "displayName", "expiresAt", "idleExpiresAt", "role", "ticketExpiresAt", "userId" },
            view.EnumerateObject().Select(p => p.Name).Order());
        Assert.Equal(user.Id, view.GetProperty("userId").GetInt32());
        Assert.Equal(role.ToString(), view.GetProperty("role").GetString());
        Assert.Equal("Synthetic Account", view.GetProperty("displayName").GetString());
        Assert.Equal(issued.AddMinutes(15), view.GetProperty("ticketExpiresAt").GetDateTime());
        Assert.Equal(absolute, view.GetProperty("expiresAt").GetDateTime());
        if (staff) Assert.Equal(issued.AddMinutes(30), view.GetProperty("idleExpiresAt").GetDateTime());
        else Assert.Equal(JsonValueKind.Null, view.GetProperty("idleExpiresAt").ValueKind);

        var row = Assert.Single(await Rows(user.Id));
        Assert.Equal(issued, row.IssuedAt);
        Assert.Equal(issued, row.LastActivityAt);
        Assert.Equal(absolute, row.ExpiresAt);
        Assert.Null(row.RevokedAt);
        clock.Now = clock.Now.AddMinutes(15).AddTicks(-1);
        using var snapshot = await client.Send("session", OK);
        Assert.Equal(text, await snapshot.Content.ReadAsStringAsync());
        Assert.Empty(PortalBrowser.SetCookies(snapshot));
        clock.Now = clock.Now.AddTicks(1);
        using var expired = await client.Send("session", Unauthorized);
        var unchanged = Assert.Single(await Rows(user.Id));
        Assert.Equal(row.Version, unchanged.Version);

        // P0 cannot issue a ticket spanning a 30-minute idle or 8-hour/7-day absolute limit.
        // Evaluate those longer server deadlines independently on persisted session values.
        if (staff)
        {
            var idle = row.LastActivityAt.AddMinutes(30);
            Assert.True(SessionPolicy.IsLive(role, row.IssuedAt, row.LastActivityAt, row.ExpiresAt, idle.AddTicks(-1)));
            Assert.False(SessionPolicy.IsLive(role, row.IssuedAt, row.LastActivityAt, row.ExpiresAt, idle));
        }
        var recent = absolute.AddMinutes(-1);
        Assert.True(SessionPolicy.IsLive(role, row.IssuedAt, recent, row.ExpiresAt, absolute.AddTicks(-1)));
        Assert.False(SessionPolicy.IsLive(role, row.IssuedAt, recent, row.ExpiresAt, absolute));
        Assert.False(SessionPolicy.IsLive(role, row.IssuedAt, recent, absolute.AddDays(1), absolute));

        // Exercise the SQL-backed validator independently of the cookie handler's own expiry.
        using var scope = host.Services.CreateScope();
        var validator = scope.ServiceProvider.GetRequiredService<ISessionValidator>();
        var ticket = new SessionTicket(user.Id, row.SessionId, role, user.SecurityStamp!, issued.AddMinutes(15));
        Assert.Null(await validator.ValidateAsync(ticket, default));
        clock.Now = clock.Now.AddMinutes(-1);
        Assert.NotNull(await validator.ValidateAsync(ticket, default));
        Assert.Null(await validator.ValidateAsync(ticket with { UserId = user.Id + 1 }, default));
        Assert.Null(await validator.ValidateAsync(ticket with { SessionId = Guid.NewGuid() }, default));
        Assert.Null(await validator.ValidateAsync(ticket with { TicketExpiresAt = absolute }, default));
        Assert.DoesNotContain(host.Logs.Entries, entry => entry.Contains(user.SecurityStamp!) || entry.Contains(user.Email!) ||
            entry.Contains(password) || client.Cookies.Values.Any(entry.Contains));
    }

    [Fact]
    public async Task EveryInvalidLoginHasTheSameDenialAndLockoutUsesAControlledClock()
    {
        using var host = NewHost();
        using var client = new PortalBrowser(host);
        using var csrf = await client.Bootstrap();
        var customer = await Insert(host, BusinessRole.Customer);
        var agent = await Insert(host, BusinessRole.Agent);
        var admin = await Insert(host, BusinessRole.Admin);
        var disabled = await Insert(host, BusinessRole.Customer, AccountState.Disabled);
        var pending = await Insert(host, BusinessRole.Agent, AccountState.PendingActivation);
        var wrong = new { email = customer.Email, password = Guid.NewGuid().ToString() };
        string? shape = null;
        async Task Deny(string path, object body)
        {
            using var result = await client.Send(path, Unauthorized, body);
            Assert.Empty(PortalBrowser.SetCookies(result));
            var problem = JsonSerializer.Deserialize<JsonElement>(await result.Content.ReadAsStringAsync());
            var fixedFields = problem.EnumerateObject().Where(p => p.Name is not ("traceId" or "instance" or "correlationId"));
            var current = string.Join("|", fixedFields.Select(p => p.Name + "=" + p.Value));
            shape ??= current;
            Assert.Equal(shape, current);
            Assert.Equal("AuthenticationRequired", problem.GetProperty("code").GetString());
        }

        await Deny("login/customer", new { email = Guid.NewGuid().ToString("N") + "@example.invalid", password });
        await Deny("login/staff", Credentials(customer));
        await Deny("login/customer", Credentials(agent));
        await Deny("login/customer", Credentials(admin));
        await Deny("login/customer", Credentials(disabled));
        await Deny("login/staff", Credentials(pending));
        for (int n = 0; n < 5; n++) await Deny("login/customer", wrong);
        await using (var db = sql.Open())
        {
            var locked = await db.Users.FindAsync(customer.Id);
            Assert.Equal(clock.Now.AddMinutes(5), locked!.LockoutEnd);
            Assert.Equal(AccountState.Active, locked.AccountState);
            var ids = new[] { customer.Id, agent.Id, admin.Id, disabled.Id, pending.Id };
            Assert.False(await db.Sessions.AnyAsync(s => ids.Contains(s.UserId)));
        }
        clock.Now = clock.Now.AddMinutes(5).AddTicks(-1);
        await Deny("login/customer", Credentials(customer));
        clock.Now = clock.Now.AddTicks(1);
        using var success = await client.Send("login/customer", OK, Credentials(customer));
        await using var final = sql.Open();
        var active = await final.Users.FindAsync(customer.Id);
        Assert.Null(active!.LockoutEnd);
        Assert.Equal(0, active.AccessFailedCount);
        Assert.Single(await Rows(customer.Id));
    }

    [Theory]
    [InlineData("stamp")]
    [InlineData("disabled")]
    [InlineData("role")]
    [InlineData("revoked")]
    [InlineData("absolute")]
    public async Task LiveStateChangesRejectAnUnexpiredProtectedCookie(string reason)
    {
        using var host = NewHost();
        using var client = new PortalBrowser(host);
        var user = await Insert(host, BusinessRole.Customer);
        using var signedIn = await SignIn(client, user);
        using var current = await client.Send("session", OK);
        await using (var db = sql.Open())
        {
            var account = db.Users.Where(u => u.Id == user.Id);
            var session = db.Sessions.Where(s => s.UserId == user.Id);
            var now = clock.Now.UtcDateTime;
            int changed = reason switch
            {
                "stamp" => await account.ExecuteUpdateAsync(s => s.SetProperty(u => u.SecurityStamp, Guid.NewGuid().ToString())),
                "disabled" => await account.ExecuteUpdateAsync(s => s.SetProperty(u => u.AccountState, AccountState.Disabled)),
                "role" => await account.ExecuteUpdateAsync(s => s.SetProperty(u => u.BusinessRole, BusinessRole.Admin)),
                "revoked" => await session.ExecuteUpdateAsync(s => s.SetProperty(u => u.RevokedAt, now)),
                _ => await session.ExecuteUpdateAsync(s => s.SetProperty(u => u.ExpiresAt, now.AddMinutes(1)))
            };
            Assert.Equal(1, changed);
        }
        if (reason == "absolute")
        {
            clock.Now = clock.Now.AddMinutes(1).AddTicks(-1);
            using var before = await client.Send("session", OK);
            clock.Now = clock.Now.AddTicks(1);
        }
        using var rejected = await client.Send("session", Unauthorized);
        using var logout = await client.Send("logout", Unauthorized, new { });
    }

    // Observe the host's authenticated feature without introducing a test route or accepting client claims.
    private sealed class SessionObserver : IStartupFilter
    {
        public SessionTicket? Ticket { get; private set; }

        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            app.Use(async (context, run) =>
            {
                context.Response.OnStarting(() =>
                {
                    Ticket = context.Features.Get<LoginGrant>()?.Ticket;
                    return Task.CompletedTask;
                });
                await run(context);
            });
            next(app);
        };
    }

    [Fact]
    public async Task RegistrationRequiresLoginAndLogoutEndsPreviouslyGrantedConversationAccess()
    {
        var observer = new SessionObserver();
        using var host = new PortalHost(keys, clock, sql.ConnectionString, configure: services =>
            services.AddSingleton<IStartupFilter>(observer));
        using var browser = new PortalBrowser(host);
        using var bootstrap = await browser.Bootstrap();
        var email = Guid.NewGuid().ToString("N") + "@example.invalid";
        using var registration = await browser.Send("register", Accepted, new
        {
            firstName = "Synthetic", lastName = "Customer", email, password, confirmation = password
        });
        using var anonymous = await browser.Send("session", Unauthorized);
        Assert.Null(observer.Ticket);
        using var login = await browser.Send("login/customer", OK, new { email = email.ToUpperInvariant(), password });
        using var authenticated = await browser.Send("session", OK);
        var ticket = Assert.IsType<SessionTicket>(observer.Ticket);
        Assert.Equal(BusinessRole.Customer, ticket.Role);

        await using var db = sql.Open();
        var owner = await db.Users.SingleAsync(u => u.Email == email);
        var row = CaseRows.Waiting(owner.Id, clock.Now.UtcDateTime);
        db.Add(row);
        await db.SaveChangesAsync();
        using var scope = host.Services.CreateScope();
        var access = scope.ServiceProvider.GetRequiredService<IConversationAccess>();
        Assert.True(await access.AuthorizeAsync(ticket, row.CaseId, ConversationOperation.Read));
        using var logout = await browser.Send("logout", NoContent, new { });
        Assert.False(await access.AuthorizeAsync(ticket, row.CaseId, ConversationOperation.Read));
    }

    private sealed class OfflineProvider() : System.Data.Common.DbException(
        "synthetic-provider-detail", new IOException("synthetic-transport-detail"));

    private sealed class OfflineValidator : ISessionValidator
    {
        public Task<SessionView?> ValidateAsync(SessionTicket ticket, CancellationToken cancellationToken) =>
            throw new InvalidOperationException("synthetic-store-detail", new OfflineProvider());
    }

    [Fact]
    public async Task ProtectedSessionFailsClosedWhenProviderWrapsATransportFailure()
    {
        using var host = NewHost();
        using var client = new PortalBrowser(host);
        var user = await Insert(host, BusinessRole.Customer);
        using var login = await SignIn(client, user);
        using var offline = new PortalHost(keys, clock, configure: services =>
            services.AddSingleton<ISessionValidator>(new OfflineValidator()));
        using var replay = new PortalBrowser(offline);
        foreach (var pair in client.Cookies) replay.Cookies.Add(pair.Key, pair.Value);
        using var failure = await replay.Send("session", ServiceUnavailable);
        var body = await failure.Content.ReadAsStringAsync();
        Assert.Empty(PortalBrowser.SetCookies(failure));
        Assert.DoesNotContain("synthetic-", body);
        Assert.DoesNotContain(user.Email!, body);
        Assert.DoesNotContain(offline.Logs.Entries, entry => entry.Contains("synthetic-") ||
            entry.Contains(user.Email!) || client.Cookies.Values.Any(entry.Contains));
        using var restored = await client.Send("session", OK);
    }

    [Fact]
    public async Task ProtectedCookiesSurviveRestartAndLogoutRevokesOnlyOneSession()
    {
        var saved = new Dictionary<string, string>();
        ApplicationUser user;
        string previousToken;
        using (var initial = NewHost())
        using (var first = new PortalBrowser(initial))
        {
            user = await Insert(initial, BusinessRole.Customer);
            using var bootstrap = await first.Bootstrap();
            previousToken = first.Cookies[PortalBrowser.Token];
            using var signedIn = await first.Send("login/customer", OK, Credentials(user));
            foreach (var pair in first.Cookies) saved.Add(pair.Key, pair.Value);
        }

        using var host = NewHost();
        using var restored = new PortalBrowser(host);
        foreach (var pair in saved) restored.Cookies.Add(pair.Key, pair.Value);
        using var live = await restored.Send("session", OK);
        using var second = new PortalBrowser(host);
        clock.Now = clock.Now.AddSeconds(1);
        using var other = await SignIn(second, user);
        var rows = await Rows(user.Id);
        Assert.Equal(2, rows.Length);
        Assert.NotEqual(rows[0].SessionId, rows[1].SessionId);
        foreach (var token in new[] { "", "invalid", previousToken, second.Cookies[PortalBrowser.Token] })
        {
            using var invalid = await restored.Send("logout", Forbidden, new { }, token: token);
        }
        Assert.All(await Rows(user.Id), row => Assert.Null(row.RevokedAt));
        using var loggedOut = await restored.Send("logout", NoContent, new { });
        Assert.Empty(restored.Cookies);
        using var repeated = await restored.Send("logout", Unauthorized, new { });
        foreach (var pair in saved) restored.Cookies.Add(pair.Key, pair.Value);
        using var replay = await restored.Send("session", Unauthorized);
        using var replayPost = await restored.Send("logout", Unauthorized, new { });
        using var unaffected = await second.Send("session", OK);
        var final = await Rows(user.Id);
        Assert.Equal(clock.Now.UtcDateTime, final[0].RevokedAt);
        Assert.Null(final[1].RevokedAt);
        Assert.Equal(rows[1].Version, final[1].Version);
    }
}
