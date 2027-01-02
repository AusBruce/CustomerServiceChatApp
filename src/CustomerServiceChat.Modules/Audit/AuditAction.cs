namespace CustomerServiceChat.Modules.Audit;

// Q63 actions. The result of an action is a separate fact.
public enum AuditAction
{
    StaffLogin,
    AgentCreated,
    AgentDisabled,
    AgentReactivated,
    AgentProfileEdited,
    ActivationResent,
    AdminTranscriptAccess,
    ConversationAssigned,
    ConversationRequeued,
    ConversationClosed,
    ConversationCancelled
}
