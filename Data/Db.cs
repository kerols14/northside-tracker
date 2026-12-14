using Microsoft.Data.Sqlite;

namespace Northside.Data;

/// <summary>Opens connections to the SQLite database.</summary>
public class Db
{
    private readonly string _connectionString;

    public Db(string connectionString) => _connectionString = connectionString;

    public SqliteConnection Open()
    {
        var conn = new SqliteConnection(_connectionString);
        conn.Open();

        // SQLite only enforces foreign keys when this is switched on for each connection.
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "PRAGMA foreign_keys = ON;";
        cmd.ExecuteNonQuery();

        return conn;
    }
}

/// <summary>Creates the database from Database/schema.sql and seed.sql on first run.</summary>
public static class DbSetup
{
    public static void EnsureCreated(string dbPath, string sqlFolder)
    {
        if (File.Exists(dbPath)) return;

        using var conn = new SqliteConnection($"Data Source={dbPath}");
        conn.Open();
        foreach (var file in new[] { "schema.sql", "seed.sql" })
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = File.ReadAllText(Path.Combine(sqlFolder, file));
            cmd.ExecuteNonQuery();
        }
    }
}
