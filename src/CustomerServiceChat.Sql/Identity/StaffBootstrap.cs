using System.Text.RegularExpressions;
using CustomerServiceChat.Modules.Agents;
using CustomerServiceChat.Modules.Identity;
using CustomerServiceChat.Sql.Agents;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CustomerServiceChat.Sql.Identity;

// Private redirected input for an explicit local command. Never bound to an HTTP action.
public sealed class LocalStaff
{
    public required string Email { get; init; }
    public required string Password { get; init; }
}

public sealed class StaffBootstrap
{
    public required string Machine { get; init; }
    public required int Port { get; init; }
    public required string Database { get; init; }
    public required string DatabaseUser { get; init; }
    public required string DatabasePassword { get; init; }
    public required LocalStaff Admin { get; init; }
    public required LocalStaff[] Agents { get; init; }

    public async Task ExecuteAsync()
    {
        if (Port is < 1024 or > 65535 or 1433 ||
            !Regex.IsMatch(Machine, @"\Acs[a-f0-9]{12}\z") ||
            !Regex.IsMatch(Database, @"\ACS_Test_[a-f0-9]{32}\z") ||
            string.IsNullOrWhiteSpace(DatabaseUser) || string.IsNullOrWhiteSpace(DatabasePassword) ||
            Agents is not { Length: > 0 } || Admin == null)
            throw new InvalidOperationException("Missing or invalid fixture configuration.");

        var connection = new SqlConnectionStringBuilder
        {
            DataSource = $"127.0.0.1,{Port}", InitialCatalog = Database, UserID = DatabaseUser,
            Password = DatabasePassword, Pooling = false, ConnectRetryCount = 0,
            TrustServerCertificate = true
        };
        // No configuration fallback, HTTP host, SQL logging providers or automatic migrations.
        await using var services = new ServiceCollection().AddSingleton(TimeProvider.System)
            .AddAccountProvisioning()
            .AddDbContext<SupportDbContext>(options =>
                SupportDbContext.ConfigureSqlServer(options, connection.ConnectionString))
            .BuildServiceProvider();
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SupportDbContext>();
        var accounts = scope.ServiceProvider.GetRequiredService<AccountProvisioning>();
        var candidates = new List<ApplicationUser>();
        var passwords = new HashSet<string>(StringComparer.Ordinal);
        foreach (var item in Agents.Prepend(Admin))
        {
            if (!item.Email.EndsWith("@example.invalid", StringComparison.OrdinalIgnoreCase) ||
                !passwords.Add(item.Password) || item.Password == DatabasePassword)
                throw new InvalidOperationException("Use distinct synthetic credentials.");
            var role = candidates.Count == 0 ? BusinessRole.Admin : BusinessRole.Agent;
            candidates.Add(accounts.NewUser("Local", role == BusinessRole.Admin ? "Admin" :
                $"Agent {candidates.Count}", item.Email, item.Password, role));
        }
        if (candidates.Select(c => c.NormalizedEmail).Distinct().Count() != candidates.Count)
            throw new InvalidOperationException("Duplicate bootstrap input.");

        await db.Database.OpenConnectionAsync();
        var machine = await db.Database.SqlQueryRaw<string>(
            "SELECT CONVERT(nvarchar(128), SERVERPROPERTY('MachineName')) AS [Value]").SingleAsync();
        if (!Machine.Equals(machine, StringComparison.OrdinalIgnoreCase) ||
            !(await db.Database.GetAppliedMigrationsAsync()).SequenceEqual(db.Database.GetMigrations()))
            throw new InvalidOperationException("Unexpected fixture identity or schema.");

        await using var transaction = await db.Database.BeginTransactionAsync();
        // Serialise the empty-table decision as well as repeat runs, including conflicting admin names.
        await db.Database.ExecuteSqlRawAsync("""
            DECLARE @result int;
            EXEC @result = sys.sp_getapplock @Resource = N'support.local-bootstrap',
                @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 10000;
            IF @result < 0 THROW 51028, 'Local provisioning is busy.', 1;
            """);
        if (await db.Users.AnyAsync(u => u.BusinessRole == BusinessRole.Admin &&
            u.NormalizedEmail != candidates[0].NormalizedEmail))
            throw new InvalidOperationException("Staff conflict.");

        foreach (var candidate in candidates)
        {
            var existing = await db.Users.SingleOrDefaultAsync(u => u.NormalizedEmail == candidate.NormalizedEmail);
            if (existing is not null)
            {
                if (existing.BusinessRole != candidate.BusinessRole ||
                    existing.NormalizedEmail != candidate.NormalizedEmail ||
                    existing.BusinessRole == BusinessRole.Agent &&
                    !await db.Agents.AnyAsync(a => a.AgentId == existing.Id))
                    throw new InvalidOperationException("Staff conflict.");
                continue;
            }
            db.Users.Add(candidate);
            await db.SaveChangesAsync();
            if (candidate.BusinessRole == BusinessRole.Agent)
            {
                db.Agents.Add(new AgentState { AgentId = candidate.Id, Preference = AgentPreference.Away });
                await db.SaveChangesAsync();
            }
        }
        await transaction.CommitAsync();
    }
}
