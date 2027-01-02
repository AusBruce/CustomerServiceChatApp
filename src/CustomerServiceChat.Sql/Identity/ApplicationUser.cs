using CustomerServiceChat.Modules.Identity;
using Microsoft.AspNetCore.Identity;

namespace CustomerServiceChat.Sql.Identity;

internal sealed class ApplicationUser : IdentityUser<int>
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required BusinessRole BusinessRole { get; set; }
    public required AccountState AccountState { get; set; }
    public required DateTime CreatedAt { get; set; }
}
