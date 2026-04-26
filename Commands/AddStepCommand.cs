using System.CommandLine;

namespace scl.Commands;

public static class AddStepCommand
{
    public static Command Build()
    {
        var addStepCmd = new Command("add", "Add a step to an exsisting workflow");
        Argument<string> workflowName = new("workflowName");
        Argument<string> stepCmd = new("command");
        Option<string> stepName = new("-n")
        {
            Description = "Name of the step to be added"
        };

        stepName.Aliases.Add("--name");

        addStepCmd.Arguments.Add(workflowName);
        addStepCmd.Arguments.Add(stepCmd);
        addStepCmd.Options.Add(stepName);

        addStepCmd.SetAction(res =>
        {
            var wfName = res.GetValue(workflowName) ?? throw new Exception("Workflow name is required");
            var cmd = res.GetValue(stepCmd) ?? throw new Exception("the command step is required");
            var nameOfStep = res.GetValue(stepName);

            var repoWf = new WorkflowRepository();
            var repo = new StepRepository();

            // validate workflow exisits
            var wfId = repoWf.GetWorkflowIdByName(wfName);

            if (wfId == null)
            {
                Console.WriteLine($"Workflow with the name {wfName} doesn't exist...");
                return;
            }

            string comma = string.IsNullOrEmpty(nameOfStep) ? "" : ", ";

            var (id, name) = repo.AddStepToWorkflow(wfId.Value, cmd, nameOfStep, null);

            if (id != -1)
                Console.WriteLine($"\nAdded step to {wfName}: [{nameOfStep}{comma}{cmd}]");

        });

        return addStepCmd;
    }
}
