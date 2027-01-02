using CustomerServiceChat.Sql.Identity;
using Microsoft.EntityFrameworkCore;

namespace CustomerServiceChat.Sql.Agents;

internal static class AgentMapping
{
    internal static void Configure(ModelBuilder model)
    {
        var agent = model.Entity<AgentState>();
        agent.ToTable("AgentState", table =>
        {
            table.HasCheckConstraint("CK_Agent_Role", "[BusinessRole] = 2");
            table.HasCheckConstraint("CK_Agent_Preference", "[Preference] IN (1,2)");
            table.HasCheckConstraint("CK_Agent_Generation", "[PresenceGeneration] >= 0");
        });
        agent.HasKey(a => a.AgentId);
        agent.Property(a => a.AgentId).ValueGeneratedNever();
        agent.HasOne<ApplicationUser>().WithOne().HasForeignKey<AgentState>(a => new { a.AgentId, a.BusinessRole })
            .HasPrincipalKey<ApplicationUser>(u => new { u.Id, u.BusinessRole });
        agent.Property(a => a.Version).IsRowVersion();
        agent.HasIndex(a => new { a.DueAt, a.AgentId }).HasFilter("[DueAt] IS NOT NULL");
    }
}
