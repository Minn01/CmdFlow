# CmdFlow

.NET 10.0 CLI tool for creating and running command-line workflows.

## Build & run

```sh
dotnet build
dotnet run -- <args>           # e.g. dotnet run -- workflow create mywf
dotnet run -- --version        # or -v
```

No tests, no CI, no formatting/lint config.

## CLI overview

```
workflow (wf) create <name> [--description|--desc]
workflow (wf) list [name]     # handler commented out
workflow (wf) delete (del) <name>  # handler commented out
step (st) add <workflow> <command> [--name|-n]  # partial stub
run (r) <workflow>            # handler commented out
--version|-v
```

Only `workflow create` and `--version` have working handlers. The rest are scaffolds — don't assume they work.

## Architecture

- **CLI**: `System.CommandLine` 2.0.9 — uses `ParseResult` + `SetAction` pattern (not `SetHandler`)
- **DB**: EF Core 10.0 + SQLite via `Microsoft.EntityFrameworkCore.Sqlite`
- **DB path**: `Program.cs` uses `Data Source=cmdflow.db` (CWD-relative). `DbFactory.cs` uses `Environment.SpecialFolder.LocalApplicationData` — only `DbFactory.Create()` is used in wired commands
- **Models**: `Workflow` → `Step` (1:N), plus `Variable` (per-workflow), `Requirement`/`Condition` (per-step), `WorkflowRun`
- **Shell execution**: `CommandRunner.RunCommand()` — uses `bash -c` (Unix) or `cmd.exe /c` (Windows)

## State

- `Repository/` files are fully commented out (legacy raw ADO.NET, replaced by EF Core)
- `ListWorkflowsCommand`, `DeleteCommand`, `RunWorkflowCommand` have no `SetAction` registered
- `AddStepCommand.SetAction` is a debug-print stub
- `CmdFlowDbContext.OnModelCreating` has no Fluent API config yet
- Step `DelayMs` is in milliseconds; the old commented code treated delay as seconds
