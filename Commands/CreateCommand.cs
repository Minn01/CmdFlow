using System.CommandLine;
using CmdFlow.Data;
using CmdFlow.Models;
// using CmdFlow.Repository;

namespace CmdFlow.Commands;

public static class CreateCommand
{
    public static Command Build()
    {
        var createCmd = new Command("create", "Create a new item");
        Argument<string> workflowName = new("workflowName");
        createCmd.Arguments.Add(workflowName);

        var description = new Option<string>("--description") {
            Description = "Description of the workflow"
        };
        description.Aliases.Add("desc");
        createCmd.Options.Add(description);

        createCmd.SetAction(res =>
        {
            // get the workflow name (argument) and description (option)
            string wfName = res.GetValue<string>(workflowName) ?? throw new Exception("Workflow name is required");
            string? desc = res.GetValue<string>(description);

            using var db = DbFactory.Create();

            // check if workflow with the same name already exisits
            if (db.Workflows.Any(w => w.Name == wfName))
            {
                Console.WriteLine($"Workflow with the name {wfName} already exists...");
                return;
            }

            // create a workflow object
            Workflow newWf = new()
            {
                Name = wfName,
                Description = desc
            };

            // add to db
            db.Workflows.Add(newWf);
            db.SaveChanges();

            Console.WriteLine($"\nCreated Workflow...\nID: {newWf.Id} | NAME: {newWf.Name}");
        });

        return createCmd;
    }
}
