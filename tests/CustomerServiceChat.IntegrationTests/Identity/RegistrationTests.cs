using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CustomerServiceChat.IntegrationTests.Persistence;
using CustomerServiceChat.Modules.Identity;
using CustomerServiceChat.Sql.Identity;
using CustomerServiceChat.Web;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Xunit.Abstractions;
using static CustomerServiceChat.IntegrationTests.Identity.RegistrationBrowser;

namespace CustomerServiceChat.IntegrationTests.Identity;

[Collection(nameof(SupportSqlFixture))]
public sealed class RegistrationTests(SupportSqlFixture sql, ITestOutputHelper output)
{
    private sealed class CountedHashes : IPasswordHasher<ApplicationUser>
    {
        private readonly PasswordHasher<ApplicationUser> inner = new();
        public int Count;
        public string HashPassword(ApplicationUser user, string password)
        {
            Interlocked.Increment(ref Count);
            return inner.HashPassword(user, password);
        }

        public PasswordVerificationResult VerifyHashedPassword(ApplicationUser user, string hash, string candidate) =>
            inner.VerifyHashedPassword(user, hash, candidate);
    }

    private readonly CountedHashes hashes = new();

    private WebApplicationFactory<Program> Host(PortalKeys keys, string? connection = null) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(host =>
        {
            keys.Configure(host);
            host.UseSetting("ConnectionStrings:Support", connection ?? sql.ConnectionString);
            host.ConfigureServices(services => services.AddSingleton<IPasswordHasher<ApplicationUser>>(hashes));
        });

    private static async Task<string> Submit(HttpClient client, Dictionary<string, string> fields)
    {
        using var response = await client.PostAsJsonAsync(Register, fields);
        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore);
        Assert.Null(response.Headers.Location);
        Assert.False(response.Headers.Contains("Set-Cookie"));
        var body = await response.Content.ReadAsStringAsync();
        var message = Assert.Single(JsonSerializer.Deserialize<JsonElement>(body).EnumerateObject());
        Assert.Equal("message", message.Name);
        Assert.Equal("Registration request received. Please sign in.", message.Value.GetString());
        var headers = response.Headers.Concat(response.Content.Headers).OrderBy(h => h.Key)
            .Select(h => h.Key + "=" + (h.Key is "Date" or "X-Correlation-ID" ? "dynamic" : string.Join(',', h.Value)));
        return body + string.Join('|', headers);
    }

    [Fact]
    public async Task Creates_only_customer_and_existing_customers_or_staff_remain_unchanged()
    {
        using var keys = new PortalKeys();
        using var host = Host(keys);
        using var client = await Client(host);
        var email = $"{Guid.NewGuid():N}@example.invalid";
        var fields = Fields("  " + email + "  ");
        var expected = await Submit(client, fields);
        await using var db = sql.Open();
        var customer = await db.Users.AsNoTracking().SingleAsync(u => u.Email == email);
        Assert.Equal(BusinessRole.Customer, customer.BusinessRole);
        Assert.Equal(AccountState.Active, customer.AccountState);
        Assert.Equal("Example", customer.FirstName);
        Assert.Equal("Resident", customer.LastName);
        Assert.Equal(email.ToUpperInvariant(), customer.NormalizedEmail);
        Assert.True(customer.LockoutEnabled && !customer.EmailConfirmed && !string.IsNullOrEmpty(customer.SecurityStamp));
        Assert.Equal(PasswordVerificationResult.Success,
            hashes.VerifyHashedPassword(customer, customer.PasswordHash!, fields["password"]));
        var existing = new List<ApplicationUser> { customer };
        foreach (var role in Enum.GetValues<BusinessRole>())
        foreach (var state in Enum.GetValues<AccountState>())
        {
            var user = SupportSqlFixture.User(role);
            user.AccountState = state;
            db.Users.Add(user);
            existing.Add(user);
        }
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        foreach (var user in existing)
        {
            var other = Fields(user.Email!.ToUpperInvariant());
            other["firstName"] = "Replacement";
            Assert.Equal(expected, await Submit(client, other));
            var actual = await db.Users.AsNoTracking().SingleAsync(a => a.Id == user.Id);
            Assert.True(actual.BusinessRole == user.BusinessRole && actual.AccountState == user.AccountState &&
                actual.FirstName == user.FirstName && actual.Email == user.Email &&
                actual.SecurityStamp == user.SecurityStamp && actual.PasswordHash == user.PasswordHash &&
                actual.ConcurrencyStamp == user.ConcurrencyStamp);
            Assert.False(await db.Sessions.AnyAsync(s => s.UserId == user.Id));
        }
        Assert.Equal(1 + existing.Count, hashes.Count);
    }

    [Fact]
    public async Task Simultaneous_case_variants_get_equal_responses_and_exactly_one_persisted_identity()
    {
        using var keys = new PortalKeys();
        using var host = Host(keys);
        using var first = await Client(host);
        using var second = await Client(host);
        var email = $"{Guid.NewGuid():N}@example.invalid";
        var replies = await Task.WhenAll(Submit(first, Fields(email)), Submit(second, Fields(email.ToUpperInvariant())));
        Assert.Equal(replies[0], replies[1]);
        Assert.Equal(2, hashes.Count);
        await using var db = sql.Open();
        var saved = await db.Users.SingleAsync(u => u.NormalizedEmail == email.ToUpperInvariant());
        Assert.Equal(BusinessRole.Customer, saved.BusinessRole);
        Assert.False(await db.Sessions.AnyAsync(s => s.UserId == saved.Id));
    }

    [Fact]
    public async Task Unrelated_unique_key_error_never_returns_an_acknowledgement()
    {
        await using var db = await sql.Blank();
        var connection = db.Database.GetConnectionString()!;
        await db.Database.MigrateAsync();
        await db.Database.ExecuteSqlRawAsync(
            "CREATE UNIQUE INDEX [SyntheticOnly] ON [support].[ApplicationUser]([FirstName])");
        using var keys = new PortalKeys();
        using var host = Host(keys, connection);
        using var client = await Client(host);
        await Submit(client, Fields("first@example.invalid"));
        using var failure = await client.PostAsJsonAsync(Register, Fields("second@example.invalid"));
        Assert.True(failure.StatusCode is HttpStatusCode.InternalServerError or HttpStatusCode.ServiceUnavailable);
        var body = await failure.Content.ReadAsStringAsync();
        Assert.False(body.Contains("SyntheticOnly") || body.Contains("example.invalid"));
        Assert.Equal(1, await db.Users.CountAsync());
    }

    [Fact]
    public async Task Warmed_alternating_addresses_do_comparable_password_work()
    {
        using var keys = new PortalKeys();
        using var host = Host(keys);
        using var client = await Client(host);
        var signup = Fields($"{Guid.NewGuid():N}@example.invalid");
        var expected = await Submit(client, signup);
        await Submit(client, signup);
        var samples = new[] { new List<double>(), new List<double>() };
        for (int round = 0; round < 5; ++round)
        for (int position = 0; position < 2; ++position)
        {
            var duplicate = (round + position) % 2;
            var input = duplicate == 1 ? signup : Fields($"{Guid.NewGuid():N}@example.invalid");
            var start = Stopwatch.GetTimestamp();
            var reply = await Submit(client, input);
            samples[duplicate].Add(Stopwatch.GetElapsedTime(start).TotalMilliseconds);
            Assert.Equal(expected, reply);
        }
        Assert.Equal(12, hashes.Count);
        var median = samples.Select(group => group.Order().ElementAt(2)).ToArray();
        output.WriteLine($"RegistrationMedian fresh={median[0]:F0}ms existing={median[1]:F0}ms");
        Assert.True(median.Max() < 3 * median.Min(), "Investigate diverging registration timing.");
    }
}
