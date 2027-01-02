using CustomerServiceChat.Modules.Conversations;
using CustomerServiceChat.Modules.Identity;
using Xunit;
using static CustomerServiceChat.Modules.Conversations.ConversationOperation;
using static CustomerServiceChat.Modules.Conversations.ConversationStatus;

namespace CustomerServiceChat.UnitTests;

public class ConversationPolicyTests
{
    private static SessionView Actor(int id, BusinessRole role) =>
        new(id, role, "Synthetic", DateTime.MaxValue, DateTime.MaxValue, null);

    [Theory]
    [InlineData(Waiting, new[] { Read, Subscribe, Send, Cancel }, new ConversationOperation[] { })]
    [InlineData(Active, new[] { Read, Subscribe, Send, Close }, new[] { Read, Subscribe, Send, Close })]
    [InlineData(Closed, new[] { Read }, new[] { Read })]
    [InlineData(Cancelled, new[] { Read }, new ConversationOperation[] { })]
    public void OnlyParticipantsReceiveStateSpecificPermissions(ConversationStatus status,
        ConversationOperation[] owner, ConversationOperation[] agent)
    {
        var known = status is Active or Closed;
        var facts = new ConversationParticipants(1, status, known ? 2 : null, known ? 3 : null);
        foreach (var op in Enum.GetValues<ConversationOperation>().Append((ConversationOperation)0))
        {
            bool Permitted(int id, BusinessRole role) => facts.Allows(Actor(id, role), op, facts.AssignmentId);
            Assert.Equal(owner.Contains(op), Permitted(1, BusinessRole.Customer));
            Assert.Equal(agent.Contains(op), Permitted(2, BusinessRole.Agent));
            Assert.False(Permitted(3, BusinessRole.Customer));
            Assert.False(Permitted(4, BusinessRole.Agent));
            Assert.False(Permitted(1, BusinessRole.Admin));
            Assert.False(Permitted(2, BusinessRole.Admin));
            Assert.False(Permitted(1, BusinessRole.Agent));
            Assert.False(Permitted(2, BusinessRole.Customer));
            Assert.False(Permitted(1, (BusinessRole)0));
            Assert.False(facts.Allows(Actor(1, BusinessRole.Customer), op, 99));
            Assert.False(facts.Allows(Actor(2, BusinessRole.Agent), op, 99));
        }
    }

    [Fact]
    public void ActiveAgentWorkAndClosureRequireTheObservedInterval()
    {
        var facts = new ConversationParticipants(1, Active, 2, 3);
        var agent = Actor(2, BusinessRole.Agent);
        var customer = Actor(1, BusinessRole.Customer);
        Assert.True(facts.Allows(agent, Read, null));
        Assert.False(facts.Allows(agent, Send, null));
        Assert.False(facts.Allows(agent, Subscribe, null));
        Assert.True(facts.Allows(customer, Send, null));
        Assert.True(facts.Allows(customer, Subscribe, null));
        Assert.False(facts.Allows(customer, Close, null));
        Assert.False(facts.Allows(agent, Close, null));
        Assert.False((facts with { Status = (ConversationStatus)0 }).Allows(customer, Read, null));
    }
}
