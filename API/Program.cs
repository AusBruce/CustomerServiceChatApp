using System.Text;
using API;
using API.Data;
using API.Entities;
using API.Extensions;
using API.Middleware;
using API.SignalR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var seed = StartupSettings.Validate(builder.Configuration, builder.Environment.IsDevelopment());

builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddIdentityServices(builder.Configuration);


var app = builder.Build();
app.UseMiddleware<ExceptionMiddleware>();
// Configure the HTTP request pipeline.
app.UseCors(x => x.AllowAnyHeader().AllowAnyMethod().AllowCredentials()
.WithOrigins("http://localhost:4200","https://localhost:4200"));

app.UseAuthentication();
app.UseAuthorization();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.MapHub<PresenceHub>("/hubs/presence");
app.MapHub<MessageHub>("/hubs/message");
app.MapFallbackToController("Index", "Fallback");

using var scope = app.Services.CreateScope();
var services = scope.ServiceProvider;
return await StartupGate.RunAsync(InitialiseDatabase, seed, Provision, () => app.Run(),
    message => app.Logger.LogError("{StartupFailure}", message));

async Task InitialiseDatabase()
{
    var context = services.GetRequiredService<DataContext>();
    await context.Database.MigrateAsync();

    await context.Database.ExecuteSqlRawAsync("DELETE FROM [Connections]");
    
    // await context.Database.ExecuteSqlRawAsync("DELETE FROM \"Connections\"");
}

Task Provision(DevelopmentSeed settings) => Seed.SeedUsers(
    services.GetRequiredService<UserManager<AppUser>>(),
    services.GetRequiredService<RoleManager<AppRole>>(), settings);
