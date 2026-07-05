using System.CommandLine;
using CmdFlow.Data;
using CmdFlow.Models;

namespace CmdFlow.Commands;

public static class AddStepCommand
{
    public static Command Build()
    {
        var addStepCmd = new Command("add", "Add a step to an exsisting workflow");
        // arguments
        Argument<string> workflowName = new("workflowName");
        Argument<string> stepCmd = new("command");

        // options
        Option<string> stepName = new("--name")
        {
            Description = "Name of the step to be added"
        };
        stepName.Aliases.Add("-n");

        Option<int> delay = new("--delay")
        {
            Description = "Delay in seconds before executing the step"
        };
        delay.Aliases.Add("-d");

        Option<bool> continueOnError = new("--coninue-on-error")
        {
            Description = "Continue executing the workflow even if this step fails"
        };
        continueOnError.Aliases.Add("-c");

        addStepCmd.Arguments.Add(workflowName);
        addStepCmd.Arguments.Add(stepCmd);
        addStepCmd.Options.Add(stepName);
        addStepCmd.Options.Add(delay);
        addStepCmd.Options.Add(continueOnError);

        addStepCmd.SetAction(res =>
        {
            // get workflow name, the step command to add, and the name
            // required fields
            string wfName = res.GetValue<string>(workflowName) ?? throw new Exception("Workflow name is required");
            string cmd = res.GetValue<string>(stepCmd) ?? throw new Exception("the command step is required");

            // optional fields
            string? nameOfStep = res.GetValue<string>(stepName);
            int? delayInSeconds = res.GetValue<int>(delay);
            bool continueOnErrorVal = res.GetValue<bool>(continueOnError);

            using var db = DbFactory.Create();
            var wf = db.Workflows.FirstOrDefault(w => w.Name == wfName);

            if (wf == null)
            {
                Console.WriteLine($"Workflow with the name {wfName} doesn't exist...");
                return;
            }

            int nextOrder = db.Steps.Where(s => s.WorkflowId == wf.Id).Any()
                ? db.Steps.Where(s => s.WorkflowId == wf.Id).Max(s => s.Order) + 1
                : 0;

            Step step = new()
            {
                WorkflowId = wf.Id,
                Command = cmd,
                Order = nextOrder
            };

            if (nameOfStep != null)
            {
                step.Name = nameOfStep;
            }

            if (delayInSeconds.HasValue)
            {
                step.DelayMs = delayInSeconds.Value * 1000;
            }

            if (continueOnErrorVal)
            {
                step.ContinueOnError = true;
            }

            db.Steps.Add(step);
            db.SaveChanges();

            Console.WriteLine($"Added step '{step.Command} to workflow...'");
        });
        return addStepCmd;
    }
}
