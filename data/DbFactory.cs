using Microsoft.EntityFrameworkCore;
using System.IO; // Required for Path and Directory utilities

namespace CmdFlow.Data;

public static class DbFactory
{
    public static CmdFlowDbContext Create()
    {
        // 1. Get the path to the system's AppData/Local folder
        string appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

        // 2. Combine it into a dedicated folder for your app (e.g., ~/.local/share/CmdFlow or AppData\Local\CmdFlow)
        string folder = Path.Combine(appData, "CmdFlow");

        // 3. CRITICAL: Make sure the folder actually exists on the machine before EF Core tries to write to it
        Directory.CreateDirectory(folder);

        // verify that the directory was created successfully
        if (!Directory.Exists(folder))
        {
            throw new Exception($"Failed to create or access the directory: {folder}");
        }

        // 4. Combine the folder path with your custom database name
        string dbPath = Path.Combine(folder, "cmdflow.db");

        // 5. Pass the absolute native path to the SQLite connection string
        var options = new DbContextOptionsBuilder<CmdFlowDbContext>()
            .UseSqlite($"Data Source={dbPath}")
            .Options;

        var db = new CmdFlowDbContext(options);
        db.Database.EnsureCreated(); // this is only for development, in production should use migrations

        return db;
    }
}
