using CustomerServiceChat.Modules.Identity;
using CustomerServiceChat.Sql.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace CustomerServiceChat.Sql;

public static class PortalSessionRegistration
{
    public static IServiceCollection AddPortalSessions(this IServiceCollection services) =>
        services.AddScoped<ISessionValidator, SessionValidator>().AddScoped<IPortalSessions, PortalSessions>();
}
