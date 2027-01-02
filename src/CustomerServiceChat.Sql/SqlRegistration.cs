using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CustomerServiceChat.Sql;

public static class SqlRegistration
{
    public static IServiceCollection AddSupportSql(this IServiceCollection services, IConfiguration configuration)
    {
        // Only the target connection belongs here. Startup must not open or initialise a database.
        services.AddScoped(_ => new SupportDatabaseOptions(configuration.GetConnectionString("Support")));
        return services.AddDbContext<SupportDbContext>((provider, options) =>
            SupportDbContext.ConfigureSqlServer(options,
                provider.GetRequiredService<SupportDatabaseOptions>().ConnectionString));
    }
}

internal sealed class SupportDatabaseOptions(string? connectionString)
{
    internal string? ConnectionString { get; } = connectionString;
}
