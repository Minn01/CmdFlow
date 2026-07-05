using System.CommandLine;
using CmdFlow.Data;
using CmdFlow.Models;
using CmdFlow.Utils;

namespace CmdFlow.Commands;

public static class RunWorkflowCommand
{
    public static Command Build()
    {
        var runCmd = new Command("run", "Run a workflow");
        runCmd.Aliases.Add("r");

        // workflow name argument
        Argument<string> identifierArg = new("identifier");
        runCmd.Arguments.Add(identifierArg);

        runCmd.SetAction(async res =>
        {
            var identifier = res.GetValue(identifierArg) ?? throw new Exception("Workflow id or name is required");
            using var db = DbFactory.Create();
            Workflow? wf;

            if (Guid.TryParse(identifier, out var wfId))
            {
                wf = db.Workflows.FirstOrDefault(wf => wf.Id == wfId);
            }
            else
            {
                wf = db.Workflows.FirstOrDefault(wf => wf.Name == identifier);
            }

            if (wf == null)
            {
                Console.WriteLine($"Workflow with the identifier {identifier} doesn't exist...");
                return;
            }

            Step[] stepsInWf = [.. db.Steps.Where(s => s.WorkflowId == wf.Id).OrderBy(s => s.Order)];

            if (stepsInWf.Length == 0)
            {
                Console.WriteLine($"Workflow({wf.Name}) has no steps to run...");
                return;
            }

            Console.WriteLine($"\nRunning workflow({wf.Name}): ...\n");

            // run each command in workflow
            foreach (var step in stepsInWf)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"---- Step #{step.Order + 1}: {step.Name ?? step.Command}");
                Console.ResetColor();

                if (step.DelayMs.HasValue)
                {
                    Console.WriteLine($"Waiting {step.DelayMs}s...");
                    await Task.Delay(step.DelayMs.Value * 1000);
                }

                var exitCode = await CommandRunner.RunCommand(step.Command);

                if (exitCode != 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\nStep failed with exit code {exitCode}. Stopping workflow.");
                    Console.ResetColor();
                    return;
                }
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nWorkflow completed successfully");
            Console.ResetColor();
        });
        return runCmd;
    }
}
