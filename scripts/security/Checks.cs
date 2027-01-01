using System.Security.Cryptography;
using API;
using API.Data;
using API.Data.Migrations;
using API.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using API.Services;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

// Never load a host, user settings, environment variables, Identity stores or a database.
static string RandomText() => Convert.ToHexString(RandomNumberGenerator.GetBytes(48));
static void Check(bool condition)
{
    if (!condition) throw new Exception("Configuration safety assertion failed.");
}

var config = new ConfigurationBuilder().AddInMemoryCollection().Build();
const string connection = "ConnectionStrings:DefaultConnection";
const string enabled = "DevelopmentSeed:Enabled";
const string member = "DevelopmentSeed:MemberPassword";
const string admin = "DevelopmentSeed:AdminPassword";

void Reject(string key, bool development = true)
{
    try
    {
        StartupSettings.Validate(config, development);
        throw new Exception($"Unexpectedly accepted {key}.");
    }
    catch (InvalidOperationException error)
    {
        // Exact allowlist also rejects echoed inputs and retained parser exceptions.
        Check(error.Message == $"Required configuration '{key}' is missing or invalid.");
        Check(error.InnerException is null);
    }
}

Reject(connection);
config[connection] = RandomText() + "=" + RandomText();
Reject(connection);
var sql = new SqlConnectionStringBuilder { DataSource = "test.invalid", InitialCatalog = "fixture", UserID = RandomText() };
config[connection] = sql.ConnectionString;
Reject(connection);
sql.Password = RandomText();
config[connection] = sql.ConnectionString + ";Connect Timeout=" + RandomText();
Reject(connection);
config[connection] = sql.ConnectionString;
Reject("TokenKey");
config["TokenKey"] = RandomText()[..32];
Reject("TokenKey");
config["TokenKey"] = new string(' ', 64);
Reject("TokenKey");
config["TokenKey"] = RandomText();
Check(StartupSettings.Validate(config, true) is null);
Check(StartupSettings.Validate(config, false) is null);
_ = new PhotoService(Options.Create(new CloudinarySettings { CloudName = "", ApiKey = "", ApiSecret = "" }));

config[enabled] = RandomText();
Reject(enabled);
config[enabled] = "true";
Reject(enabled, false);
Reject(member);
config[member] = RandomText()[..6];
Reject(member);
config[member] = RandomText() + "Aa1";
Check(StartupSettings.Validate(config, true) is { AdminPassword: null });
config[admin] = config[member];
Reject(admin);
config[admin] = RandomText() + "Bb2";
var seed = StartupSettings.Validate(config, true);
Check(seed is not null && seed.MemberPassword == config[member] && seed.AdminPassword == config[admin]);
config[enabled] = "false";
Check(StartupSettings.Validate(config, true) is null);
// Compare every required column against the approved migration without opening SQL.
using (var db = new DataContext(new DbContextOptionsBuilder<DataContext>().UseSqlServer(sql.ConnectionString).Options))
{
    var required = db.Model.GetRelationalModel().Tables
        .SelectMany(t => t.Columns.Select(c => (t.Name, c.Name, c.StoreType, c.IsNullable))).ToHashSet();
    var migration = new SqlInitial().UpOperations.OfType<CreateTableOperation>()
        .SelectMany(t => t.Columns.Select(c => (t.Name, c.Name, c.ColumnType!, c.IsNullable)));
    Check(required.Count > 0 && required.SetEquals(migration));
}
await StartupChecks.Run(seed!);
Console.WriteLine("Configuration checks passed.");
