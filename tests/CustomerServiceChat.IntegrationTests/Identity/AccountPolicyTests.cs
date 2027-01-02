using System.Text;
using CustomerServiceChat.Modules.Identity;
using CustomerServiceChat.Web;
using Xunit;

namespace CustomerServiceChat.IntegrationTests.Identity;

public sealed class AccountPolicyTests
{
    [Fact]
    public void One_policy_bounds_names_addresses_and_passwords()
    {
        Assert.False(AccountPolicy.ValidName("  "));
        Assert.True(AccountPolicy.ValidName(new string('a', 256)));
        Assert.False(AccountPolicy.ValidName(new string('a', 257)));
        Assert.True(AccountPolicy.ValidEmail(" test@example.invalid "));
        foreach (var address in new[] { "", "a@", "a@@b.invalid", "x y@example.invalid",
                     "x\r\n@example.invalid", "test@.invalid", "a@-bad.invalid", "a@example..invalid" })
            Assert.False(AccountPolicy.ValidEmail(address));
        Assert.False(AccountPolicy.ValidPassword(new string(' ', 128)));
        Assert.False(AccountPolicy.ValidPassword(new string('x', 14)));
        Assert.True(AccountPolicy.ValidPassword(new string('x', 15)));
        Assert.True(AccountPolicy.ValidPassword(string.Concat(Enumerable.Repeat("🌏", 128))));
        Assert.False(AccountPolicy.ValidPassword(new string('x', 129)));
    }

    [Fact]
    public async Task Bootstrap_fails_closed_for_missing_configuration_or_non_development()
    {
        foreach (var value in new[] { "", "{}", "null", "invalid" })
            Assert.Equal(1, await BootstrapCommand.RunAsync(new MemoryStream(Encoding.UTF8.GetBytes(value)), true));
        using var unopened = new MemoryStream([1]);
        Assert.Equal(1, await BootstrapCommand.RunAsync(unopened, false));
        Assert.Equal(0, unopened.Position);
    }
}
