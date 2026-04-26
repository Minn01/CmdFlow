using System.CommandLine;
using scl.Commands;

// initialize database
DbInit.Initialize();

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

// workflow commands
root.Subcommands.Add(wfCmd);

// workflow step commands
root.Subcommands.Add(stepCmd);

// list commands 
root.Subcommands.Add(ListWorkFlowsCommand.Build());

// run workflow commands
root.Subcommands.Add(RunWorkflowCommand.Build());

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

res.Invoke();
