using System.Reflection;
using Npgsql;

namespace DualLedger.Infrastructure.Data;

public static class MigrationRunner
{
    public static async Task RunAsync(string connectionString)
    {
        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync();

        await using (var cmd = new NpgsqlCommand())
        {
            cmd.Connection = conn;
            cmd.CommandText = """
                CREATE TABLE IF NOT EXISTS "__Migrations" (
                    "Id" SERIAL PRIMARY KEY,
                    "Name" VARCHAR(500) NOT NULL,
                    "AppliedAt" TIMESTAMP NOT NULL DEFAULT NOW()
                )
                """;
            await cmd.ExecuteNonQueryAsync();
        }

        var assembly = Assembly.GetExecutingAssembly();
        var resourceNames = assembly.GetManifestResourceNames()
            .Where(n => n.Contains(".Data.Migrations.") && n.EndsWith(".sql"))
            .OrderBy(n => n)
            .ToList();

        foreach (var resourceName in resourceNames)
        {
            var migrationName = resourceName
                .Replace("DualLedger.Infrastructure.Data.Migrations.", "")
                .Replace(".sql", "");

            var alreadyApplied = await CheckIfApplied(conn, migrationName);
            if (alreadyApplied)
                continue;

            await using var stream = assembly.GetManifestResourceStream(resourceName);
            if (stream is null) continue;

            using var reader = new StreamReader(stream);
            var sql = await reader.ReadToEndAsync();

            await using var tran = await conn.BeginTransactionAsync();

            await using (var cmd = new NpgsqlCommand(sql, conn, tran))
            {
                await cmd.ExecuteNonQueryAsync();
            }

            await using (var cmd = new NpgsqlCommand())
            {
                cmd.Connection = conn;
                cmd.Transaction = tran;
                cmd.CommandText = """INSERT INTO "__Migrations" ("Name") VALUES (@Name)""";
                cmd.Parameters.AddWithValue("Name", migrationName);
                await cmd.ExecuteNonQueryAsync();
            }

            await tran.CommitAsync();
        }
    }

    private static async Task<bool> CheckIfApplied(NpgsqlConnection conn, string name)
    {
        await using var cmd = new NpgsqlCommand(
            """SELECT COUNT(1) FROM "__Migrations" WHERE "Name" = @Name""", conn);
        cmd.Parameters.AddWithValue("Name", name);
        var count = (long)(await cmd.ExecuteScalarAsync())!;
        return count > 0;
    }
}
