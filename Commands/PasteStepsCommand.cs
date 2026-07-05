using System.CommandLine;
using CmdFlow.Data;
using CmdFlow.Models;

namespace CmdFlow.Commands;

public static class PasteStepsCommand
{
    public static Command Build()
    {
        var pasteStepsCmd = new Command("paste", "Paste steps into an existing workflow");
        pasteStepsCmd.Aliases.Add("ps");

        var wfNameArg = new Argument<string>("workflowName")
        {
            Description = "Name of the workflow to paste steps into"
        };

        pasteStepsCmd.Arguments.Add(wfNameArg);

        pasteStepsCmd.SetAction(res =>
                {
                    string wfName = res.GetValue<string>(wfNameArg)
                        ?? throw new Exception("Workflow name is required");

                    using var db = DbFactory.Create();

                    var workflow = db.Workflows.FirstOrDefault(w => w.Name == wfName);

                    if (workflow == null)
                    {
                        Console.WriteLine($"Workflow '{wfName}' doesn't exist.");
                        return;
                    }

                    Console.WriteLine("Paste your commands below.");
                    Console.WriteLine("Press Ctrl+D (macOS/Linux) or Ctrl+Z then Enter (Windows) when finished.\n");

                    var steps = new List<Step>();

                    string? line;
                    int order = db.Steps
                        .Where(s => s.WorkflowId == workflow.Id)
                        .Count();

                    while ((line = Console.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        steps.Add(new Step
                        {
                            WorkflowId = workflow.Id,
                            Command = line.Trim(),
                            Order = order++
                        });
                    }

                    db.Steps.AddRange(steps);
                    db.SaveChanges();

                    Console.WriteLine($"\nAdded {steps.Count} step(s).");
                });

        return pasteStepsCmd;
    }
}
