using System.Linq.Expressions;
using System.Reflection;
using System.Security.Claims;
using API;
using API.Data;
using API.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Query;

internal static class StartupChecks
{
    public static async Task Run(DevelopmentSeed settings)
    {
        var failures = new List<string>();
        async Task Test(string id, Func<Task<bool>> check)
        {
            try
            {
                if (await check()) return;
            }
            catch (Exception) { /* Never forward test input or exception text. */ }
            failures.Add(id);
        }

        await Test("SEC-011", async () =>
        {
            int served = 0, provisioned = 0;
            var errors = new List<string>();
            var status = await StartupGate.RunAsync(
                () => Task.FromException(new Exception(settings.MemberPassword, new Exception(settings.AdminPassword))),
                settings, _ => { provisioned++; return Task.CompletedTask; }, () => served++, errors.Add);
            if (status == 0 || served != 0 || provisioned != 0 ||
                errors is not ["Database initialisation failed. Check configuration and database availability."])
                return false;
            errors.Clear();
            status = await StartupGate.ReadyAsync(() => Task.FromException(new Exception(settings.AdminPassword)),
                () => served++, errors.Add);
            return status != 0 && served == 0 &&
                errors is ["Database initialisation failed. Check configuration and database availability."];
        });

        await Test("SEC-012", async () =>
        {
            foreach (var seed in new DevelopmentSeed?[] { null, settings })
            {
                var steps = new List<string>();
                var status = await StartupGate.RunAsync(
                    () => { steps.Add("database"); return Task.CompletedTask; }, seed,
                    _ => { steps.Add("fixture"); return Task.CompletedTask; },
                    () => steps.Add("serve"), _ => steps.Add("error"));
                if (status != 0 || !(seed is null ? steps is ["database", "serve"]
                    : steps is ["database", "fixture", "serve"])) return false;
            }
            var events = new List<string>();
            var ready = await StartupGate.ReadyAsync(() => { events.Add("check"); return Task.CompletedTask; },
                () => events.Add("serve"), _ => events.Add("error"));
            return ready == 0 && events is ["check", "serve"];
        });

        async Task<bool> Reject(Fixture fixture, string message)
        {
            int served = 0;
            var errors = new List<string>();
            var status = await StartupGate.RunAsync(() => Task.CompletedTask, settings, fixture.SeedAsync,
                () => served++, errors.Add);
            return status != 0 && served == 0 && errors.SequenceEqual([message]);
        }

        await Test("SEC-013", async () =>
        {
            var f = new Fixture(settings.MemberPassword, "role");
            return await Reject(f, "Development role creation failed.") && f.Writes is ["role"];
        });
        await Test("SEC-014", async () =>
        {
            var f = new Fixture(settings.MemberPassword, "member role");
            return await Reject(f, "Development member role assignment failed.") &&
                f.Writes is ["role", "role", "role", "member", "member role"];
        });
        await Test("SEC-015", async () =>
        {
            var f = new Fixture(settings.AdminPassword!, "admin roles");
            return await Reject(f, "Development administrator role assignment failed.") &&
                f.Writes is ["role", "role", "role", "member", "member role", "admin", "admin roles"];
        });
        await Test("SEC-016", async () =>
        {
            foreach (var fault in new[] { "member role", "admin roles", "existing" })
            {
                var f = new Fixture(settings.MemberPassword, fault);
                if (fault == "existing") f.Users.Add(new AppUser
                    { UserName = "unrelated", KnownAs = "Test", Gender = "", City = "", Country = "" });
                else if (!await Reject(f, fault == "member role" ? "Development member role assignment failed."
                    : "Development administrator role assignment failed.")) return false;

                var writes = f.Writes.Count;
                var original = f.Users.ToArray();
                for (int attempt = 0; attempt < 2; attempt++)
                    if (!await Reject(f, "Development seeding requires an empty user store.") ||
                        f.Writes.Count != writes || !original.SequenceEqual(f.Users)) return false;
            }

            var unexpected = new Fixture(settings.MemberPassword, "claims");
            unexpected.Roles.Add("Member");
            if (!await Reject(unexpected, "Unexpected development role configuration.") ||
                unexpected.Writes.Count != 0) return false;

            foreach (var account in new[] { "member", "admin" })
            {
                var failed = new Fixture(settings.MemberPassword, account);
                if (!await Reject(failed, account == "member" ? "Development member creation failed."
                    : "Development administrator creation failed.") || failed.Writes.Last() != account) return false;
            }

            var fresh = new Fixture(settings.MemberPassword, "");
            fresh.Roles.Add("Member");
            await fresh.SeedAsync(new DevelopmentSeed(settings.MemberPassword, null));
            return fresh.Writes is ["role", "role", "member", "member role"];
        });

        if (failures.Count > 0) throw new Exception("Failed: " + string.Join(", ", failures));
    }

    private sealed class Fixture(string sensitive, string fault)
    {
        public bool HasClaims => fault == "claims";
        public List<AppUser> Users { get; } = [];
        public List<string> Roles { get; } = [];
        public List<string> Writes { get; } = [];

        public Task SeedAsync(DevelopmentSeed seed) =>
            Seed.SeedUsers(new UsersStub(this), new RolesStub(this), seed);

        public Task<IdentityResult> Write(string operation, Action? commit = null)
        {
            Writes.Add(operation);
            if (operation == fault)
                return Task.FromResult(IdentityResult.Failed(new IdentityError { Description = sensitive }));
            commit?.Invoke();
            return Task.FromResult(IdentityResult.Success);
        }
    }

    // No provider or database. Fail on any unplanned store call.
    public class NoStore : DispatchProxy
    {
        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) =>
            throw new InvalidOperationException();
    }

    private sealed class UsersStub(Fixture f) : UserManager<AppUser>(
        DispatchProxy.Create<IUserStore<AppUser>, NoStore>(), null!, null!, null!, null!, null!, null!, null!, null!)
    {
        public override IQueryable<AppUser> Users => new UserQuery(f.Users);
        public override Task<IdentityResult> CreateAsync(AppUser user, string password) =>
            f.Write(user.UserName == "fixture" ? "member" : "admin", () => f.Users.Add(user));
        public override Task<IdentityResult> AddToRoleAsync(AppUser user, string role) => f.Write("member role");
        public override Task<IdentityResult> AddToRolesAsync(AppUser user, IEnumerable<string> roles) =>
            f.Write("admin roles");
    }

    private sealed class UserQuery(IEnumerable<AppUser> users) : EnumerableQuery<AppUser>(users),
        IQueryable<AppUser>, IAsyncQueryProvider
    {
        IQueryProvider IQueryable.Provider => this;
        public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken) =>
            (TResult)(object)Task.FromResult(((IQueryProvider)this).Execute<bool>(expression));
    }

    private sealed class RolesStub(Fixture f) : RoleManager<AppRole>(
        DispatchProxy.Create<IRoleStore<AppRole>, NoStore>(), null!, null!, null!, null!)
    {
        public override Task<AppRole?> FindByNameAsync(string name) =>
            Task.FromResult(f.Roles.Contains(name) ? new AppRole { Name = name, NormalizedName = name.ToUpperInvariant() } : null);
        public override Task<IList<Claim>> GetClaimsAsync(AppRole role) =>
            Task.FromResult<IList<Claim>>(f.HasClaims ? [new Claim("fixture", "unexpected")] : []);
        public override Task<IdentityResult> CreateAsync(AppRole role) => f.Write("role", () => f.Roles.Add(role.Name!));
    }
}
