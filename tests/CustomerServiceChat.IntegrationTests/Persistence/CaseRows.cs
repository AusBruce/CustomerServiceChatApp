using CustomerServiceChat.Modules.Agents;
using CustomerServiceChat.Modules.Conversations;
using CustomerServiceChat.Modules.Identity;
using CustomerServiceChat.Sql.Agents;
using CustomerServiceChat.Sql.Conversations;
using Microsoft.EntityFrameworkCore;

namespace CustomerServiceChat.IntegrationTests.Persistence;

internal static class CaseRows
{
    internal static async Task<int> Agent(this SupportSqlFixture sql)
    {
        var id = await sql.InsertUser(BusinessRole.Agent);
        await using var db = sql.Open();
        db.Add(new AgentState { AgentId = id, Preference = AgentPreference.Available });
        await db.SaveChangesAsync();
        return id;
    }

    internal static Conversation Waiting(int customer, DateTime time, Guid? create = null, string? reference = null) =>
        new()
        {
            CustomerId = customer, CreateId = create ?? Guid.NewGuid(), CreatedAt = time, CurrentQueuedAt = time,
            Category = CaseCategory.GeneralEnquiry, Status = ConversationStatus.Waiting, OrderReference = reference
        };

    internal static Conversation Active(int customer, DateTime time, int agent, byte slot)
    {
        var row = Waiting(customer, time);
        row.Status = ConversationStatus.Active;
        row.AgentId = agent;
        row.Slot = slot;
        row.FirstAssignedAt = time;
        return row;
    }

    internal static ConversationAssignment Interval(Conversation row) => new()
    {
        CaseId = row.CaseId, AgentId = row.AgentId!.Value, Slot = row.Slot!.Value, AcceptedAt = row.FirstAssignedAt!.Value
    };

    internal static async Task<ConversationAssignment> InsertActive(this SupportSqlFixture sql, Conversation row)
    {
        await using var db = sql.Open();
        await using var transaction = await db.Database.BeginTransactionAsync();
        db.Add(row);
        await db.SaveChangesAsync();
        var interval = Interval(row);
        db.Add(interval);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return interval;
    }
}
