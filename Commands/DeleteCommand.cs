using System.CommandLine;

namespace scl.Commands;

public static class DeleteCommand
{
    public static Command Build()
    {
        var deleteCmd = new Command("delete", "Delete an exisisting workflow");
        deleteCmd.Aliases.Add("del");

        Argument<string> workflowName = new("workflowName");
        deleteCmd.Arguments.Add(workflowName);

        deleteCmd.SetAction(res =>
        {
            var wfName = res.GetValue(workflowName) ?? throw new Exception("Workflow name is required");
            var repo = new WorkflowRepository();
            var (id, name) = repo.DeleteWorkFlow(wfName);
            // if (id != -1) Console.WriteLine($"\nCreated Workflow...\nID: {id} | NAME: {name}");
        });

        return deleteCmd;
    }
}
