using System.Threading;
using System.Threading.Tasks;
using CustomerServiceChat.Modules.Identity;

namespace CustomerServiceChat.Modules.Conversations;

public enum ConversationOperation { Read = 1, Subscribe, Send, Cancel, Close }

// Use the original protected ticket, including on every live invocation and delivery.
public interface IConversationAccess
{
    Task<bool> AuthorizeAsync(SessionTicket ticket, long caseId, ConversationOperation operation,
        long? expectedAssignmentId = null, CancellationToken cancellationToken = default);
}

// A decision for one operation. The adapter supplies a verified open or final closing interval.
public sealed record ConversationParticipants(
    int CustomerId, ConversationStatus Status, int? AgentId, long? AssignmentId)
{
    public bool Allows(SessionView actor, ConversationOperation operation, long? expectedAssignmentId)
    {
        if (expectedAssignmentId.HasValue && expectedAssignmentId != AssignmentId) return false;

        bool owner = actor.Role == BusinessRole.Customer && actor.UserId == CustomerId;
        bool assigned = actor.Role == BusinessRole.Agent && actor.UserId == AgentId && AssignmentId.HasValue;
        if (!owner && !assigned) return false;

        return Status switch
        {
            ConversationStatus.Waiting => owner && operation is ConversationOperation.Read
                or ConversationOperation.Subscribe or ConversationOperation.Send or ConversationOperation.Cancel,
            ConversationStatus.Active => operation switch
            {
                ConversationOperation.Read => true,
                ConversationOperation.Subscribe or ConversationOperation.Send => owner || expectedAssignmentId.HasValue,
                ConversationOperation.Close => expectedAssignmentId.HasValue,
                _ => false
            },
            ConversationStatus.Closed => operation == ConversationOperation.Read,
            ConversationStatus.Cancelled => owner && operation == ConversationOperation.Read,
            _ => false
        };
    }
}
