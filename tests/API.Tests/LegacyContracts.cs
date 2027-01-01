using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using API.Data;
using API.DTOs;
using API.Entities;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace API.Tests;

public class SetupGuards
{
    [Theory]
    [InlineData("legacy", 14444)]
    [InlineData("csabcdef123456", 1433)]
    [InlineData("csabcdef123456", 0)]
    public async Task RejectUnsafeDescriptor(string marker, int port)
    {
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            DisposableDatabase.CreateAsync(marker, port, SqlFixture.RandomValue()));
        Assert.Equal("Disposable database setup failed.", error.Message);
        Assert.Null(error.InnerException);
    }
}

public partial class LegacyContracts(SqlFixture sql) : IClassFixture<SqlFixture>
{
    private async Task<HttpClient> Login(WebApplicationFactory<Program> host, string name)
    {
        var client = host.CreateClient();
        var response = await client.PostAsJsonAsync("/api/account/login",
            new { username = name, password = sql.Credential });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var user = await response.Content.ReadFromJsonAsync<UserDto>();
        Assert.Equal(name, user!.Username);
        Assert.False(string.IsNullOrWhiteSpace(user.Token));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", user.Token);
        return client;
    }

    [Fact]
    public async Task SignInRequiresValidCredentialsAndThreadRequiresAuthentication()
    {
        await using var host = sql.Host();
        using var client = host.CreateClient();
        foreach (var name in new[] { "alice", "unknown" })
        {
            using var reply = await client.PostAsJsonAsync("/api/account/login",
                new { username = name, password = SqlFixture.RandomValue() });
            Assert.Equal(HttpStatusCode.Unauthorized, reply.StatusCode);
            Assert.False((await reply.Content.ReadAsStringAsync()).Contains("token", StringComparison.OrdinalIgnoreCase));
        }
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/messages/thread/bob")).StatusCode);
        using var member = await Login(host, "alice");
        Assert.Equal(HttpStatusCode.Forbidden, (await member.GetAsync("/api/admin/users-with-roles")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await member.GetAsync("/api/messages/thread/bob")).StatusCode);
    }

    [Fact]
    public async Task UpdateChangesProfileFieldsOnlyAndPreservesLogin()
    {
        await using var host = sql.Host();
        using var client = await Login(host, "carol");
        using var reply = await client.PutAsJsonAsync("/api/users", new
        {
            city = "City", country = "Country", introduction = "Intro", interests = "Interests",
            lookingFor = "Looking", userName = "renamed", knownAs = "changed", email = "ignored"
        });
        Assert.Equal(HttpStatusCode.NoContent, reply.StatusCode);
        await using var db = sql.Database();
        var saved = await db.Users.SingleAsync(u => u.UserName == "carol");
        Assert.Equal(("City", "Country", "Intro", "Interests", "Looking"),
            (saved.City, saved.Country, saved.Introduction, saved.Interests, saved.LookingFor));
        Assert.Equal("carol", saved.KnownAs);
        Assert.Null(saved.Email);
        using var again = await Login(host, "carol");
        var dto = await again.GetFromJsonAsync<MemberDto>("/api/users/carol");
        Assert.Equal("City", dto!.City);
        Assert.Null(dto.PhotoUrl);
    }

    [Fact]
    public async Task OnlyParticipantsCanReadOrDeleteThePersistedPairMessage()
    {
        await using var host = sql.Host();
        using var sender = await Login(host, "alice");
        using var other = await Login(host, "carol");
        var response = await sender.PostAsJsonAsync("/api/messages",
            new { recipientUsername = "bob", content = "rest-pair" });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var message = (await response.Content.ReadFromJsonAsync<MessageDto>())!;
        await using var db = sql.Database();
        var saved = await db.Messages.AsNoTracking().SingleAsync(m => m.Id == message.Id);
        Assert.Equal(("alice", "bob", "rest-pair"), (saved.SenderUsername, saved.RecipientUsername, saved.Content));
        Assert.Null(saved.DateRead);

        // The thread endpoint always scopes one side to the caller, so denial means an empty list.
        foreach (var peer in new[] { "alice", "bob" })
            Assert.Empty((await other.GetFromJsonAsync<MessageDto[]>("/api/messages/thread/" + peer))!);
        Assert.Equal(HttpStatusCode.Forbidden, (await other.DeleteAsync("/api/messages/" + message.Id)).StatusCode);
        var untouched = await db.Messages.AsNoTracking().SingleAsync(m => m.Id == saved.Id);
        Assert.False(untouched.SenderDeleted || untouched.RecipientDeleted);
        Assert.Null(untouched.DateRead);
        Assert.Equal(saved.Content, untouched.Content);

        await using var reload = sql.Host();
        using var recipient = await Login(reload, "bob");
        var thread = await recipient.GetFromJsonAsync<MessageDto[]>("/api/messages/thread/alice");
        Assert.Contains(thread!, m => m.Id == message.Id && m.Content == saved.Content);
    }

    [Fact]
    public async Task TwoColdStartsPreserveRowsAndNeverProvisionAnAdministrator()
    {
        await using var db = sql.Database();
        db.Groups.Add(new Group
        {
            Name = "restart-sentinel",
            Connections = [new Connection { ConnectionId = "retained", Username = "carol" }]
        });
        await db.SaveChangesAsync();
        var before = await Counts(db);
        Assert.Equal(3, before.Users);
        Assert.Equal(0, before.Roles);
        for (var i = 0; i < 2; i++)
        {
            await using var host = sql.Host();
            using var client = host.CreateClient();
            Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/messages")).StatusCode);
            await using var check = sql.Database();
            Assert.Equal(before, await Counts(check));
            Assert.True(await check.Connections.AnyAsync(c => c.ConnectionId == "retained"));
            Assert.False(await check.Users.AnyAsync(u => u.NormalizedUserName == "ADMIN"));
        }
    }

    private static async Task<(int Users, int Roles, int Groups, int Connections, int Messages)> Counts(DataContext db) =>
        (await db.Users.CountAsync(), await db.Roles.CountAsync(), await db.Groups.CountAsync(),
         await db.Connections.CountAsync(), await db.Messages.CountAsync());

    [Fact]
    public async Task PopulatedFixtureRetainsSqlInitialAndDateOnlyRows()
    {
        await using var db = sql.Database();
        var level = await db.Database.SqlQueryRaw<int>(
            "SELECT CAST(compatibility_level AS int) AS [Value] FROM sys.databases WHERE name = DB_NAME()")
            .SingleAsync();
        Assert.Equal(160, level);
        Assert.Equal(["20250224073927_SqlInitial"], await db.Database.GetAppliedMigrationsAsync());
        Assert.Empty(await db.Database.GetPendingMigrationsAsync());
        var birthday = new DateOnly(1990, 1, 1);
        Assert.Equal(3, await db.Users.CountAsync(u => u.DateOfBirth == birthday));
        Assert.Equal(birthday, await db.Users.Where(u => u.UserName == "alice")
            .Select(u => u.DateOfBirth).SingleAsync());
    }

    private static HubConnection Hub(WebApplicationFactory<Program> host, HttpClient member, string peer,
        HttpTransportType transport) =>
        new HubConnectionBuilder().WithUrl("https://localhost/hubs/message?user=" + peer, options =>
        {
            options.Transports = transport;
            options.HttpMessageHandlerFactory = _ => host.Server.CreateHandler();
            var bearer = member.DefaultRequestHeaders.Authorization!;
            options.AccessTokenProvider = () => Task.FromResult(bearer.Parameter);
            if (transport == HttpTransportType.WebSockets)
            {
                options.WebSocketFactory = async (context, ct) =>
                {
                    var socket = host.Server.CreateWebSocketClient();
                    socket.ConfigureRequest = request => request.Headers.Authorization = bearer.ToString();
                    return await socket.ConnectAsync(context.Uri, ct);
                };
            }
        }).Build();

    private static async Task<MessageDto[]> Connect(HubConnection hub, CancellationToken timeout)
    {
        var thread = new TaskCompletionSource<MessageDto[]>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var handler = hub.On<MessageDto[]>("ReceiveMessageThread", items => { thread.TrySetResult(items); });
        await hub.StartAsync(timeout);
        return await thread.Task.WaitAsync(timeout);
    }

    [Theory]
    [InlineData(HttpTransportType.LongPolling, "hub-pair")]
    [InlineData(HttpTransportType.WebSockets, "socket-pair")]
    public async Task TwoHubClientsReceiveOneStoredMessageAndReloadItOnReconnect(
        HttpTransportType transport, string content)
    {
        await using var host = sql.Host();
        using var sender = await Login(host, "alice");
        using var recipient = await Login(host, "bob");
        await using var first = Hub(host, sender, "bob", transport);
        await using var second = Hub(host, recipient, "alice", transport);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(45));
        var ct = timeout.Token;
        await Connect(first, ct);
        await Connect(second, ct);
        Assert.NotEqual(first.ConnectionId, second.ConnectionId);
        var echo = new TaskCompletionSource<MessageDto>(TaskCreationOptions.RunContinuationsAsynchronously);
        var received = new TaskCompletionSource<MessageDto>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var a = first.On<MessageDto>("NewMessage", m => { echo.TrySetResult(m); });
        using var b = second.On<MessageDto>("NewMessage", m => { received.TrySetResult(m); });
        await first.InvokeAsync("SendMessage", new { recipientUsername = "bob", content }, ct);
        var item = await received.Task.WaitAsync(ct);
        Assert.Equal(item.Id, (await echo.Task.WaitAsync(ct)).Id);
        Assert.Equal(("alice", "bob", content), (item.SenderUsername, item.RecipientUsername, item.Content));
        await using var db = sql.Database();
        var stored = await db.Messages.SingleAsync(m => m.Content == content, ct);
        Assert.Equal(item.Id, stored.Id);
        Assert.NotNull(stored.DateRead);
        await second.StopAsync(ct);
        var history = await Connect(second, ct);
        Assert.Single(history, m => m.Id == item.Id && m.Content == stored.Content);
    }
}
