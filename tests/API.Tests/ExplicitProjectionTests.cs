using API.Data;
using API.Entities;
using API.Helpers;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace API.Tests;

public class ExplicitProjectionTests
{
    [Fact]
    public void SqlServerSelectsPhotosButNoCredentialsOrPrivateMetadata()
    {
        using var db = new DesignTimeDataContextFactory().CreateDbContext([]);
        var members = db.Users.Where(u => u.DateOfBirth <= new DateOnly(2000, 1, 1))
            .OrderBy(u => u.Created).Select(DtoProjections.Member).Skip(1).Take(2).ToQueryString();
        var messages = db.Messages.OrderBy(m => m.MessageSent).Select(DtoProjections.Message).ToQueryString();
        Assert.Contains("[DateOfBirth] <=", members);
        Assert.Contains("OFFSET", members);
        Assert.Contains("[MessageSent]", messages);
        foreach (var query in new[] { members, messages })
        {
            Assert.Contains("[Photos]", query);
            Assert.Contains("[IsMain]", query);
            Assert.Contains("[Url]", query);
            foreach (var field in new[] { "PasswordHash", "SecurityStamp", "ConcurrencyStamp", "Email",
                         "PhoneNumber", "AccessFailedCount", "TwoFactorEnabled", "publicId" })
                Assert.DoesNotContain(field, query, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public void SentMessageUsesMainPhotoAndUtcEvenWhenRecipientHasNoPhoto()
    {
        var sender = new AppUser { KnownAs = "sender", City = "", Country = "", Gender = "" };
        sender.Photos.Add(new Photo { Url = "secondary" });
        sender.Photos.Add(new Photo { Url = "main", IsMain = true });
        var item = new Message
        {
            Sender = sender, SenderUsername = "sender", RecipientUsername = "recipient",
            Recipient = new AppUser { KnownAs = "recipient", City = "", Country = "", Gender = "" },
            Content = "synthetic", MessageSent = new DateTime(2025, 3, 1)
        };
        var dto = DtoProjections.ToMessage(item);
        Assert.Equal("main", dto.SenderPhotoUrl);
        Assert.Null(dto.RecipientPhotoUrl);
        Assert.Null(dto.DateRead);
        Assert.Equal(item.MessageSent.Ticks, dto.MessageSent.Ticks);
        Assert.Equal(DateTimeKind.Utc, dto.MessageSent.Kind);
    }
}
