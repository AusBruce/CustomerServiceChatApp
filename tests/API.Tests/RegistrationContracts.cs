using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace API.Tests;

public partial class LegacyContracts
{
    [Fact]
    public async Task RegisterPersistsOnlyProfileFieldsAndSupportsLogin()
    {
        await using var host = sql.Host();
        using var client = host.CreateClient();
        await using var db = sql.Database();
        var name = "New" + SqlFixture.RandomValue()[..12];
        // The legacy registration DTO permits at most eight characters.
        var password = SqlFixture.RandomValue()[^8..];
        var request = new
        {
            userName = name, password, knownAs = "New member", gender = "test",
            dateOfBirth = "2000-02-29", city = "City", country = "Country",
            email = "ignored", emailConfirmed = true
        };
        var normalized = name.ToUpperInvariant();
        Assert.False(await db.Users.AnyAsync(u => u.NormalizedUserName == normalized));
        try
        {
            using var created = await client.PostAsJsonAsync("/api/account/register", request);
            await CheckSession(created);
            var user = await db.Users.AsNoTracking().SingleAsync(u => u.NormalizedUserName == normalized);
            Assert.Equal(name.ToLowerInvariant(), user.UserName);
            Assert.Equal(new DateOnly(2000, 2, 29), user.DateOfBirth);
            Assert.Equal((request.knownAs, request.gender, request.city, request.country),
                (user.KnownAs, user.Gender, user.City, user.Country));
            Assert.Null(user.Email);
            Assert.False(user.EmailConfirmed);
            using var login = await client.PostAsJsonAsync("/api/account/login", new { userName = name, password });
            await CheckSession(login);
        }
        finally
        {
            // Restore the disposable class fixture even if an assertion fails.
            await db.Users.Where(u => u.NormalizedUserName == normalized).ExecuteDeleteAsync();
        }

        async Task CheckSession(HttpResponseMessage response)
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var json = await response.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal(["gender", "knownAs", "photoUrl", "token", "username"],
                json.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
            Assert.Equal(name.ToLowerInvariant(), json.GetProperty("username").GetString());
            Assert.Equal(request.knownAs, json.GetProperty("knownAs").GetString());
            Assert.Equal(request.gender, json.GetProperty("gender").GetString());
            Assert.Null(json.GetProperty("photoUrl").GetString());
            Assert.False(string.IsNullOrWhiteSpace(json.GetProperty("token").GetString()));
        }
    }
}
