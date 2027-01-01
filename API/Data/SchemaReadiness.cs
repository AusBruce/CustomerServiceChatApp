using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public static class SchemaReadiness
{
    public static async Task CheckAsync(string connectionString)
    {
        // Use an isolated context with no logging providers, retry policy or schema management.
        var options = new DbContextOptionsBuilder<DataContext>().UseSqlServer(connectionString).Options;
        await using var db = new DataContext(options);
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT [MigrationId] FROM [dbo].[__EFMigrationsHistory] ORDER BY [MigrationId];
            SELECT t.name, c.name, TYPE_NAME(c.user_type_id), c.max_length, c.is_nullable
            FROM sys.tables AS t JOIN sys.columns AS c ON t.object_id = c.object_id
            WHERE t.schema_id = SCHEMA_ID(N'dbo');
            """;
        await using var rows = await command.ExecuteReaderAsync();
        var history = new List<string>();
        while (await rows.ReadAsync()) history.Add(rows.GetString(0));
        if (history.Count == 0 || !history.SequenceEqual(db.Database.GetMigrations()))
            throw new InvalidOperationException();

        // A history row alone cannot establish that the required schema is still present.
        await rows.NextResultAsync();
        var actual = new HashSet<(string, string, string, bool)>();
        while (await rows.ReadAsync())
        {
            var type = rows.GetString(2);
            if (type == "nvarchar")
            {
                var bytes = rows.GetInt16(3);
                type += bytes == -1 ? "(max)" : $"({bytes / 2})";
            }
            actual.Add((rows.GetString(0), rows.GetString(1), type, rows.GetBoolean(4)));
        }

        foreach (var table in db.Model.GetRelationalModel().Tables)
        foreach (var column in table.Columns)
            if (!actual.Contains((table.Name, column.Name, column.StoreType, column.IsNullable)))
                throw new InvalidOperationException();
    }
}
