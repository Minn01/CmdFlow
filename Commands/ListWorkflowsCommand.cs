using System.CommandLine;

public static class ListWorkFlowsCommand
{
    public static Command Build()
    {
        var listCmd = new Command("list", "List all workflows");
        listCmd.Aliases.Add("ls");
        Argument<string?> workflowName = new("workflowName");
        workflowName.Arity = ArgumentArity.ZeroOrOne;
        listCmd.Arguments.Add(workflowName);

        listCmd.SetAction(res =>
        {
            var wfName = res.GetValue(workflowName);
            if (string.IsNullOrEmpty(wfName))
            {
                List<Workflow> workflows = new WorkflowRepository().GetWorkflows();

                Console.WriteLine("\nList of workflows:");
                foreach (Workflow wf in workflows)
                {
                    Console.WriteLine($"{wf.Id}\t{wf.Name}");
                }
                Console.WriteLine();
            }
            else
            {
                List<Step> stepsInWf = new WorkflowRepository().GetStepsForWorkFlow(wfName);

                Console.WriteLine($"\nList of workflows for {wfName}:");
                foreach (Step step in stepsInWf)
                {
                    Console.WriteLine($"Step#{step.Id}: {step.Name} -> {step.Command}");
                }
                Console.WriteLine();
            }
        });

        return listCmd;
    }
}
