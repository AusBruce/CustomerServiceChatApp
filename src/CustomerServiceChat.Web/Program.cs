using CustomerServiceChat.Sql;
using CustomerServiceChat.Sql.Identity;

namespace CustomerServiceChat.Web;

public sealed class Program
{
    public static async Task<int> Main(string[] args)
    {
        if (args.Contains("--bootstrap-staff"))
        {
            bool local = args is ["--bootstrap-staff"] && Console.IsInputRedirected &&
                Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") == "Development" &&
                Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") is null or "Development";
            int code = await BootstrapCommand.RunAsync(Console.OpenStandardInput(), local);
            if (code != 0) Console.Error.WriteLine("Staff bootstrap refused.");
            return code;
        }
        var builder = WebApplication.CreateBuilder(args);
        AddSupportModules(builder.Services);
        builder.Services.AddSupportSql(builder.Configuration);

        builder.Services.AddAccountProvisioning();
        builder.Services.AddPortalSessions();
        builder.Services.AddConversationAccess();
        builder.AddHttpSafety();
        builder.AddPortalSecurity();
        var app = builder.Build();
        app.UseHttpSafety();
        app.UsePortalSecurity();
        app.MapControllers();
        await app.RunAsync();
        return 0;
    }

    private static void AddSupportModules(IServiceCollection services)
    {
        // Shared clock for application services. Persisted ordering remains the SQL adapter's responsibility.
        services.AddSingleton(TimeProvider.System);
    }
}
