using Microsoft.Data.SqlClient;

namespace API;

public static class StartupSettings
{
    // Parse only. No connection or service resolution before all checks succeed.
    public static DevelopmentSeed? Validate(IConfiguration config, bool isDevelopment)
    {
        SqlConnectionStringBuilder sql;
        try
        {
            sql = new SqlConnectionStringBuilder(config.GetConnectionString("DefaultConnection") ?? "");
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException or OverflowException
                                   or NotSupportedException or InvalidCastException)
        {
            // SqlClient diagnostics may contain parts of the supplied input.
            throw Invalid("ConnectionStrings:DefaultConnection");
        }

        if (string.IsNullOrWhiteSpace(sql.DataSource) || string.IsNullOrWhiteSpace(sql.InitialCatalog)
            || (!sql.IntegratedSecurity &&
                (string.IsNullOrWhiteSpace(sql.UserID) || string.IsNullOrWhiteSpace(sql.Password))))
            throw Invalid("ConnectionStrings:DefaultConnection");

        var key = config["TokenKey"];
        if (string.IsNullOrWhiteSpace(key) || key.Trim().Length < 64)
            throw Invalid("TokenKey");

        return SeedSettings(config, isDevelopment);
    }

    internal static DevelopmentSeed? SeedSettings(IConfiguration config, bool isDevelopment)
    {
        var flag = config["DevelopmentSeed:Enabled"];
        if (flag is null) return null;
        if (!bool.TryParse(flag, out var enabled) || (enabled && !isDevelopment))
            throw Invalid("DevelopmentSeed:Enabled");
        if (!enabled) return null;

        var member = SeedPassword(config, "DevelopmentSeed:MemberPassword");
        var admin = config["DevelopmentSeed:AdminPassword"] is null
            ? null : SeedPassword(config, "DevelopmentSeed:AdminPassword");
        if (admin == member) throw Invalid("DevelopmentSeed:AdminPassword");
        return new DevelopmentSeed(member, admin);
    }

    private static string SeedPassword(IConfiguration config, string key)
    {
        var value = config[key];
        if (value is null || value.Length < 12 || !value.Any(char.IsAsciiDigit)
            || !value.Any(char.IsAsciiLetterLower) || !value.Any(char.IsAsciiLetterUpper))
            throw Invalid(key);
        return value;
    }

    private static InvalidOperationException Invalid(string key) =>
        new($"Required configuration '{key}' is missing or invalid.");
}

// Avoid a record's generated ToString for credential-bearing settings.
public sealed class DevelopmentSeed(string memberPassword, string? adminPassword)
{
    public string MemberPassword { get; } = memberPassword;
    public string? AdminPassword { get; } = adminPassword;
}
