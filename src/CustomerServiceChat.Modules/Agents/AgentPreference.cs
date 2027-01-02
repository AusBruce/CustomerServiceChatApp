namespace CustomerServiceChat.Modules.Agents;

// Connectivity and full capacity are derived separately from the agent's preference.
public enum AgentPreference : byte
{
    Available = 1,
    Away = 2
}
