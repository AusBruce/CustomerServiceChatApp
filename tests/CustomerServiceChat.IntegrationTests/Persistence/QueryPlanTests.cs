using System.Text.RegularExpressions;
using System.Xml.Linq;
using CustomerServiceChat.Modules.Conversations;
using CustomerServiceChat.Sql;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Xunit.Abstractions;
using static CustomerServiceChat.IntegrationTests.Persistence.CaseRows;

namespace CustomerServiceChat.IntegrationTests.Persistence;

[Collection(nameof(SupportSqlFixture))]
public sealed class QueryPlanTests(SupportSqlFixture sql, ITestOutputHelper output)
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
        await VerifyPlan(db, "queue", queue.ToQueryString());
        await VerifyPlan(db, "inbox", inbox.ToQueryString());
    }

    private async Task VerifyPlan(SupportDbContext db, string label, string query)
    {
        await using var command = (SqlCommand)db.Database.GetDbConnection().CreateCommand();
        command.CommandText = "SET SHOWPLAN_XML ON";
        await command.ExecuteNonQueryAsync();
        try
        {
            command.CommandText = query;
            var plan = XDocument.Parse((string)(await command.ExecuteScalarAsync())!);
            XNamespace ns = "http://schemas.microsoft.com/sqlserver/2004/07/showplan";
            // Plans contain statements and parameter values. Emit only the approved access-path fields.
            var foundCaseAccess = false;
            foreach (var op in plan.Descendants(ns + "RelOp"))
            {
                var operation = (string?)op.Attribute("PhysicalOp");
                if (operation is not ("Clustered Index Seek" or "Clustered Index Scan" or "Index Seek" or "Index Scan"))
                    continue;
                foreach (var item in op.Elements(ns + "IndexScan").Elements(ns + "Object"))
                {
                    var table = (string?)item.Attribute("Table");
                    if (table is not ("[Conversation]" or "[ConversationAssignment]")) continue;
                    var index = ((string?)item.Attribute("Index"))?.Trim('[', ']');
                    if (index is null || !Regex.IsMatch(index, @"\A(?:PK_Conversation(?:Assignment)?|(?:IX|AK)_Conversation(?:Assignment)?_[A-Za-z0-9_]+)\z"))
                        continue;
                    output.WriteLine($"SupportPlan {label} {operation} {index}");
                    foundCaseAccess |= table == "[Conversation]";
                }
            }
            Assert.True(foundCaseAccess, "Missing conversation access path.");
        }
        finally
        {
            command.CommandText = "SET SHOWPLAN_XML OFF";
            await command.ExecuteNonQueryAsync();
        }
    }
}
