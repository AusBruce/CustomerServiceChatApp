using System.Xml.Linq;
using CustomerServiceChat.Modules.Conversations;
using CustomerServiceChat.Sql;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Xunit;
using static CustomerServiceChat.IntegrationTests.Persistence.CaseRows;

namespace CustomerServiceChat.IntegrationTests.Persistence;

[Collection(nameof(SupportSqlFixture))]
public sealed class QueryPlanTests(SupportSqlFixture sql)
{
    [Fact]
    public async Task Queue_and_inbox_break_time_ties_by_case_and_compile_on_SQL_Server()
    {
        var time = DateTime.UtcNow;
        var agent = await sql.Agent();
        var reference = string.Concat(Enumerable.Repeat("🌏", 50));
        var waiting = Waiting(await sql.InsertUser(), time, reference: reference);
        var other = Waiting(await sql.InsertUser(), time);
        await using var db = sql.Open();
        db.AddRange(waiting, other);
        await db.SaveChangesAsync();
        var first = Active(await sql.InsertUser(), time, agent, 1);
        var second = Active(await sql.InsertUser(), time, agent, 2);
        await sql.InsertActive(first);
        await sql.InsertActive(second);
        db.ChangeTracker.Clear();
        Assert.Equal(reference, (await db.Conversations.SingleAsync(c => c.CaseId == waiting.CaseId)).OrderReference);

        var queue = db.Conversations.Where(c => c.Status == ConversationStatus.Waiting)
            .OrderBy(c => c.CurrentQueuedAt).ThenBy(c => c.CaseId).Select(c => c.CaseId);
        var ids = new[] { waiting.CaseId, other.CaseId };
        Assert.Equal(ids.Order(), (await queue.ToListAsync()).Where(ids.Contains));
        var inbox = from c in db.Conversations
                    join a in db.Assignments on c.CaseId equals a.CaseId
                    where c.AgentId == agent && c.Status == ConversationStatus.Active && a.EndedAt == null
                    orderby a.AcceptedAt, c.CaseId
                    select c.CaseId;
        Assert.Equal([first.CaseId, second.CaseId], await inbox.ToListAsync());

        // Use the real SQL optimizer. The choice of a scan vs seek depends on fixture cardinality.
        await db.Database.OpenConnectionAsync();
        await VerifyPlan(db, queue.ToQueryString());
        await VerifyPlan(db, inbox.ToQueryString());
    }

    private static async Task VerifyPlan(SupportDbContext db, string query)
    {
        await using var command = (SqlCommand)db.Database.GetDbConnection().CreateCommand();
        command.CommandText = "SET SHOWPLAN_XML ON";
        await command.ExecuteNonQueryAsync();
        try
        {
            command.CommandText = query;
            var plan = XDocument.Parse((string)(await command.ExecuteScalarAsync())!);
            XNamespace ns = "http://schemas.microsoft.com/sqlserver/2004/07/showplan";
            Assert.NotEmpty(plan.Descendants(ns + "RelOp"));
            Assert.Contains(plan.Descendants(ns + "Object"), item =>
                (string?)item.Attribute("Table") == "[Conversation]" && item.Attribute("Index") != null);
        }
        finally
        {
            command.CommandText = "SET SHOWPLAN_XML OFF";
            await command.ExecuteNonQueryAsync();
        }
    }
}
