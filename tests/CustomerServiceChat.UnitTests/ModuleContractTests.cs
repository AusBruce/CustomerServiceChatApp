using CustomerServiceChat.Modules.Agents;
using CustomerServiceChat.Modules.Conversations;
using CustomerServiceChat.Modules.Identity;
using CustomerServiceChat.Modules.Messaging;
using Xunit;

namespace CustomerServiceChat.UnitTests;

public class ModuleContractTests
{
    [Fact]
    public void PersistedCodesAreStableAndNeverGrantDefaultRolesOrStates()
    {
        Codes<BusinessRole>("Customer", "Agent", "Admin");
        Codes<AccountState>("PendingActivation", "Active", "Disabled");
        Codes<AgentPreference>("Available", "Away");
        Codes<ConversationStatus>("Waiting", "Active", "Closed", "Cancelled");
        Codes<MessageKind>("Human", "Assigned", "Cancelled", "Closed", "Requeued");
    }

    private static void Codes<T>(params string[] expected) where T : struct, Enum
    {
        Assert.Equal(typeof(byte), Enum.GetUnderlyingType(typeof(T)));
        Assert.Equal(expected, Enum.GetNames<T>());
        Assert.Equal(Enumerable.Range(1, expected.Length), Enum.GetValues<T>().Select(value => Convert.ToInt32(value)));
    }
}
