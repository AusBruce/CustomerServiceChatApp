using CustomerServiceChat.Sql.Agents;
using CustomerServiceChat.Sql.Identity;
using CustomerServiceChat.Sql.Conversations;
using CustomerServiceChat.Sql.Messaging;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CustomerServiceChat.Sql;

internal sealed class SupportDbContext(DbContextOptions<SupportDbContext> options)
    : IdentityUserContext<ApplicationUser, int>(options)
{
    internal DbSet<UserSession> Sessions => Set<UserSession>();
    internal DbSet<AgentState> Agents => Set<AgentState>();

    internal DbSet<Conversation> Conversations => Set<Conversation>();
    internal DbSet<ConversationAssignment> Assignments => Set<ConversationAssignment>();

    internal DbSet<Message> Messages => Set<Message>();

    internal static void ConfigureSqlServer(DbContextOptionsBuilder options, string? connection) =>
        options.UseSqlServer(connection, sql => sql.UseCompatibilityLevel(160)
            .MigrationsHistoryTable("__EFMigrationsHistory", "support"));

    protected override void ConfigureConventions(ModelConfigurationBuilder conventions)
    {
        base.ConfigureConventions(conventions);
        conventions.Properties<DateTime>().HaveConversion<UtcConverter>().HavePrecision(7);
    }

    protected override void OnModelCreating(ModelBuilder model)
    {
        base.OnModelCreating(model);
        model.HasDefaultSchema("support");
        IdentityMapping.Configure(model);
        AgentMapping.Configure(model);
        ConversationMapping.Configure(model);
        MessageMapping.Configure(model);
        foreach (var foreignKey in model.Model.GetEntityTypes().SelectMany(entity => entity.GetForeignKeys()))
            foreignKey.DeleteBehavior = DeleteBehavior.NoAction;
    }

    private sealed class UtcConverter() : ValueConverter<DateTime, DateTime>(
        value => RequireUtc(value), value => DateTime.SpecifyKind(value, DateTimeKind.Utc))
    {
        private static DateTime RequireUtc(DateTime value) => value.Kind == DateTimeKind.Utc
            ? value : throw new ArgumentException("Support timestamps must be UTC.");
    }
}

// EF metadata and SQL script generation must never read runtime settings or open a database.
internal sealed class SupportDesignTimeFactory : IDesignTimeDbContextFactory<SupportDbContext>
{
    public SupportDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<SupportDbContext>();
        SupportDbContext.ConfigureSqlServer(builder, null);
        return new SupportDbContext(builder.Options);
    }
}
