using System.CommandLine;

namespace scl.Commands;

public static class CreateCommand
{
    public static Command Build()
    {
        var createCmd = new Command("create", "Create a new item");
        Argument<string> workflowName = new("workflowName");
        createCmd.Arguments.Add(workflowName);

        createCmd.SetAction(res =>
        {
            var wfName = res.GetValue(workflowName) ?? throw new Exception("Workflow name is required");
            var repo = new WorkflowRepository();
            var (id, name) = repo.Create(wfName);
            if (id != -1) Console.WriteLine($"\nCreated Workflow...\nID: {id} | NAME: {name}");
        });

        return createCmd;
    }
}