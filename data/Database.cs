using System.IO;
using Microsoft.Data.Sqlite;

public static class Database
{
    private static readonly string projectRoot =
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../"));

    private static readonly string dbPath =
        Path.Combine(projectRoot, "data", "app.db");

    private static readonly string connectionString =
        $"Data Source={dbPath}";

    public static SqliteConnection GetConnection()
    {
        return new SqliteConnection(connectionString);
    }
}