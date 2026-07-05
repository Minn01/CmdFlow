using Microsoft.EntityFrameworkCore;
using System.CommandLine;
using CmdFlow.Commands;
using CmdFlow.Data;
using System.Security;

// setup database
var options = new DbContextOptionsBuilder<CmdFlowDbContext>()
    .UseSqlite("Data Source=cmdflow.db")
    .Options;

using var db = new CmdFlowDbContext(options);

// setup root command
RootCommand root = new("CmdFlow - A simple command-line workflow engine");

// the step command and aliases
var wfCmd = new Command("workflow", "Commands related to workflows");
wfCmd.Aliases.Add("wf");

// subcommands of workflow command
var wfSubCmds = new[] {
    CreateCommand.Build(),
    DeleteCommand.Build(),
};

// the step command and aliases
var stepCmd = new Command("step", "Commands related to steps");
stepCmd.Aliases.Add("st");

// subcommands of step command
var stepSubCmds = new[] {
    AddStepCommand.Build(),
    PasteStepsCommand.Build(),
};

// adding subcommands to their parent commands
foreach (var cmd in wfSubCmds)
{
    wfCmd.Subcommands.Add(cmd);
}

foreach (var cmd in stepSubCmds)
{
    stepCmd.Subcommands.Add(cmd);
}

// version option
var versionOpt = VersionController.Build();
root.Options.Add(versionOpt);

root.SetAction(VersionController.VersionHandler());

// workflow commands
root.Subcommands.Add(wfCmd);

// workflow step commands
root.Subcommands.Add(stepCmd);

// list commands
root.Subcommands.Add(ListWorkFlowsCommand.Build());

// run workflow commands
root.Subcommands.Add(RunWorkflowCommand.Build());

// 2.0.9 handles parsing cleanly via ParseResult
ParseResult res = root.Parse(args);

if (res.Errors.Count > 0)
{
    Console.WriteLine("Error parsing command-line arguments:");
    foreach (var error in res.Errors)
    {
        Console.WriteLine($"  {error.Message}");
    }
    return;
}

// Invoke the action configured via SetAction
res.Invoke();
