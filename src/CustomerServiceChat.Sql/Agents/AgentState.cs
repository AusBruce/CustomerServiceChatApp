using CustomerServiceChat.Modules.Agents;
using CustomerServiceChat.Modules.Identity;

namespace CustomerServiceChat.Sql.Agents;

internal sealed class AgentState
{
    public required int AgentId { get; init; }
    public BusinessRole BusinessRole { get; init; } = BusinessRole.Agent;
    public required AgentPreference Preference { get; set; }
    public long PresenceGeneration { get; set; }
    public DateTime? LastObservedAt { get; set; }
    public DateTime? OfflineSince { get; set; }
    public DateTime? DueAt { get; set; }
    public byte[] Version { get; private set; } = [];
}
