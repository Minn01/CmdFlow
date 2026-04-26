using Microsoft.Data.Sqlite;

public static class DbInit
{
    public static void Initialize()
    {
        using var connection = Database.GetConnection();
        connection.Open();

        var cmd = connection.CreateCommand();

        cmd.CommandText = @"
        CREATE TABLE IF NOT EXISTS workflows (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            name TEXT NOT NULL UNIQUE
        );

        CREATE TABLE IF NOT EXISTS steps (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            workflow_id INTEGER NOT NULL,
            name TEXT,
            command TEXT NOT NULL,
            order_index INTEGER NOT NULL,
            delay INTEGER DEFAULT 0,

            FOREIGN KEY (workflow_id) 
                REFERENCES workflows(id)
                ON DELETE CASCADE
        );
        ";

        cmd.ExecuteNonQuery();
    }
}