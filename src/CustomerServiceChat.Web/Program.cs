using CustomerServiceChat.Sql;

namespace CustomerServiceChat.Web;

public sealed class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        AddSupportModules(builder.Services);
        builder.Services.AddSupportSql(builder.Configuration);

        builder.AddHttpSafety();
        var app = builder.Build();
        app.UseHttpSafety();
        app.MapControllers();
        app.Run();
    }

    private static void AddSupportModules(IServiceCollection services)
    {
        // Shared clock for application services. Persisted ordering remains the SQL adapter's responsibility.
        services.AddSingleton(TimeProvider.System);
    }
}
