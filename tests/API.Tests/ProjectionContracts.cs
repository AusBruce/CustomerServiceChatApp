using System.Text.Json;
using API.Data;
using API.Entities;
using API.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace API.Tests;

public class MigrationContracts
{
    [Fact]
    public void SqlInitialStillMatchesCurrentModel()
    {
        using var db = new DataContext(new DbContextOptionsBuilder<DataContext>().UseSqlServer().Options);
        Assert.Equal(["20250224073927_SqlInitial"], db.Database.GetMigrations());
        Assert.False(db.Database.HasPendingModelChanges());
    }
}

public partial class LegacyContracts
{
    // Compare the exact public shape, including nested properties. Never log a response body.
    private static JsonElement Payload(object dto, params string[] keys)
    {
        var json = JsonSerializer.SerializeToElement(dto, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.Equal(keys.Order(), json.EnumerateObject().Select(p => p.Name).Order());
        return json;
    }

    [Fact]
    public async Task MemberLikesAndMessageProjectionsPreservePayloadsAndSqlRoundTrips()
    {
        await using var host = sql.Host();
        await using var scope = host.Services.CreateAsyncScope();
        var commands = 0;
        await using var db = sql.Database(() => commands++);
        // Roll back synthetic rows. No other contract depends on test order.
        await using var transaction = await db.Database.BeginTransactionAsync();
        var created = new DateTime(2025, 3, 1, 12, 30, 0, DateTimeKind.Utc);
        AppUser Member(string name, int age) => new()
        {
            UserName = name, KnownAs = name, City = "City", Country = "Country", Gender = "fixture",
            DateOfBirth = new DateOnly(DateTime.Today.Year - age, 1, 1), Created = created.AddDays(age)
        };
        var first = Member("first", 30);
        var second = Member("second", 32);
        first.Photos.Add(new Photo { Url = "secondary", publicId = "private" });
        first.Photos.Add(new Photo { Url = "main", IsMain = true });
        db.Users.AddRange(first, second, Member("excluded", 16));
        db.Likes.Add(new UserLike { SourceUser = first, TargetUser = second });
        db.Likes.Add(new UserLike { SourceUser = second, TargetUser = first });
        foreach (var i in new[] { 0, 1 })
            db.Messages.Add(new Message
            {
                Sender = first, SenderUsername = first.UserName!, Recipient = second,
                RecipientUsername = second.UserName!, Content = $"item-{i}", MessageSent = created.AddMinutes(i),
                DateRead = i == 0 ? created.AddHours(1) : null
            });
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        var users = ActivatorUtilities.CreateInstance<UserRepository>(scope.ServiceProvider, db);
        var messages = ActivatorUtilities.CreateInstance<MessageRepository>(scope.ServiceProvider, db);
        var likes = ActivatorUtilities.CreateInstance<LikesRepository>(scope.ServiceProvider, db);

        commands = 0;
        var page = await users.GetMembersAsync(new UserParams
            { Gender = "fixture", OrderBy = "created", PageSize = 1, PageNumber = 2 });
        Assert.Equal(2, commands);
        Assert.Equal((2, 2, 2), (page.TotalCount, page.CurrentPage, page.TotalPages));
        var member = Assert.Single(page);
        Assert.Equal((first.Id, "first", "main", 30), (member.Id, member.UserName, member.PhotoUrl, member.Age));
        Assert.Equal(DateTimeKind.Utc, member.LastActive.Kind);
        var profile = Payload(member, "id", "userName", "knownAs", "gender", "age", "photoUrl", "photos",
            "created", "lastActive", "city", "country", "introduction", "lookingFor", "interests");
        Assert.Equal("2025-03-31T12:30:00Z", profile.GetProperty("created").GetString());
        Assert.Null(profile.GetProperty("introduction").GetString());
        Assert.Equal(2, member.Photos!.Count);
        var main = Assert.Single(member.Photos, p => p.IsMain);
        Assert.Equal("main", Payload(main, "id", "url", "isMain").GetProperty("url").GetString());

        commands = 0;
        var withoutPhoto = await users.GetMemberAsync("second");
        Assert.Equal(1, commands);
        Assert.Null(withoutPhoto!.PhotoUrl);
        Assert.Empty(withoutPhoto.Photos!);

        commands = 0;
        var mutual = await likes.GetUserLikes(new LikesParams { UserId = second.Id, Predicate = "mutual" });
        Assert.Equal(3, commands);
        Assert.Equal(first.Id, Assert.Single(mutual).Id);

        commands = 0;
        var inbox = await messages.GetMessagesForUser(new MessageParams { Username = "second", Container = "Inbox" });
        Assert.Equal(2, commands);
        Assert.Equal(["item-1", "item-0"], inbox.Select(m => m.Content));
        Assert.Equal(first.Id, inbox[0].SenderId);
        Assert.Equal(second.Id, inbox[0].RecipientId);
        Assert.Equal("main", inbox[0].SenderPhotoUrl);
        Assert.Null(inbox[0].RecipientPhotoUrl);
        Assert.Null(inbox[0].DateRead);
        Assert.Equal(DateTimeKind.Utc, inbox[1].DateRead!.Value.Kind);
        var message = Payload(inbox[1], "id", "senderId", "recipientId", "senderUsername", "recipientUsername",
            "senderPhotoUrl", "recipientPhotoUrl", "content", "messageSent", "dateRead");
        Assert.Equal("2025-03-01T12:30:00Z", message.GetProperty("messageSent").GetString());
        Assert.Equal("2025-03-01T13:30:00Z", message.GetProperty("dateRead").GetString());

        commands = 0;
        var thread = await messages.GetMessageThread("first", "second");
        Assert.Equal(2, commands);
        Assert.Equal(["item-0", "item-1"], thread.Select(m => m.Content));
    }
}
