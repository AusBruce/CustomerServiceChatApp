using API;
using API.Data;
using API.Extensions;
using API.Middleware;
using API.SignalR;

if (args is ["setup-disposable"])
{
    try
    {
        return await DisposableDatabase.SetupAsync();
    }
    catch (Exception)
    {
        Console.Error.WriteLine("Invalid disposable fixture input.");
        return 1;
    }
}

var builder = WebApplication.CreateBuilder(args);
try
{
    // Even in Development the request-serving process never accepts seed opt-in.
    StartupSettings.Validate(builder.Configuration, isDevelopment: false);
}
catch (InvalidOperationException)
{
    Console.Error.WriteLine("Missing or invalid required API configuration.");
    return 1;
}

builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddIdentityServices(builder.Configuration);

var app = builder.Build();
app.UseMiddleware<ExceptionMiddleware>();
app.UseCors(x => x.AllowAnyHeader().AllowAnyMethod().AllowCredentials()
    .WithOrigins("http://localhost:4200", "https://localhost:4200"));

app.UseAuthentication();
app.UseAuthorization();

// The isolated fixture uses the separately built Angular client on port 4200.
// Never serve the historical, checked-in bundle from this mode.
var standaloneApi = args is ["fixture-api"];
if (!standaloneApi)
{
    app.UseDefaultFiles();
    app.UseStaticFiles();
}

app.MapControllers();
app.MapHub<PresenceHub>("/hubs/presence");
app.MapHub<MessageHub>("/hubs/message");
if (!standaloneApi) app.MapFallbackToController("Index", "Fallback");

return await StartupGate.ReadyAsync(
    () => SchemaReadiness.CheckAsync(app.Configuration.GetConnectionString("DefaultConnection")!),
    () => { if (args is not ["check-schema"]) app.Run(); },
    message => app.Logger.LogError("{StartupFailure}", message));

public partial class Program { }
