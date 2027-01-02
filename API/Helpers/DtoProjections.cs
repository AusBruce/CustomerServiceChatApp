using System.Linq.Expressions;
using API.DTOs;
using API.Entities;
using API.Extensions;

namespace API.Helpers;

public static class DtoProjections
{
    // Keep filtering and navigation reads in SQL. As in the legacy projections,
    // only the final DTO computes age and restores UTC on datetime2 values.
    public static readonly Expression<Func<AppUser, MemberDto>> Member = user => new MemberDto
    {
        Id = user.Id,
        UserName = user.UserName,
        KnownAs = user.KnownAs,
        Gender = user.Gender,
        Age = user.DateOfBirth.CalculateAge(),
        Created = DateTime.SpecifyKind(user.Created, DateTimeKind.Utc),
        LastActive = DateTime.SpecifyKind(user.LastActive, DateTimeKind.Utc),
        City = user.City,
        Country = user.Country,
        Introduction = user.Introduction,
        LookingFor = user.LookingFor,
        Interests = user.Interests,
        PhotoUrl = user.Photos.Where(p => p.IsMain).Select(p => p.Url).FirstOrDefault(),
        Photos = user.Photos.Select(p => new PhotoDto
        {
            Id = p.Id, Url = p.Url, IsMain = p.IsMain
        }).ToList()
    };

    public static readonly Expression<Func<Message, MessageDto>> Message = item => new MessageDto
    {
        Id = item.Id,
        SenderId = item.SenderId,
        SenderUsername = item.SenderUsername,
        SenderPhotoUrl = item.Sender.Photos.Where(p => p.IsMain).Select(p => p.Url).FirstOrDefault(),
        RecipientId = item.RecipientId,
        RecipientUsername = item.RecipientUsername,
        RecipientPhotoUrl = item.Recipient.Photos.Where(p => p.IsMain).Select(p => p.Url).FirstOrDefault(),
        Content = item.Content,
        DateRead = item.DateRead.HasValue ? DateTime.SpecifyKind(item.DateRead.Value, DateTimeKind.Utc) : null,
        MessageSent = DateTime.SpecifyKind(item.MessageSent, DateTimeKind.Utc)
    };

    // REST and hub sends already have both users with photos loaded.
    public static readonly Func<Message, MessageDto> ToMessage = Message.Compile();
}
