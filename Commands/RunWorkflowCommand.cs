using System.CommandLine;

public static class RunWorkflowCommand
{
    public static Command Build()
    {
        var runCmd = new Command("run", "Run a workflow");
        runCmd.Aliases.Add("r");

        // workflow name argument
        Argument<string> workflowName = new("workflowName");
        runCmd.Arguments.Add(workflowName);

        runCmd.SetAction(async res =>
        {
            var wfName = res.GetValue(workflowName) ?? throw new Exception("Workflow name is required");
            var repoWf = new WorkflowRepository();

            // get workflow id by name
            var wfId = repoWf.GetWorkflowIdByName(wfName);

            if (wfId == null)
            {
                Console.WriteLine($"Workflow with the name {wfName} doesn't exist...");
                return;
            }

            // get commands steps of workflow
            var stepCmdsOfWf = repoWf.GetStepsForWorkFlow(wfName);

            Console.WriteLine($"\nRunning workflow: {wfName}...\n");

            // run each command in workflow
            foreach (var step in stepCmdsOfWf)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"---- Step #{step.OrderNum + 1}: {step.Name ?? step.Command}");
                Console.ResetColor();

                if (step.Delay.HasValue)
                {
                    Console.WriteLine($"Waiting {step.Delay}s...");
                    await Task.Delay(step.Delay.Value * 1000);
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