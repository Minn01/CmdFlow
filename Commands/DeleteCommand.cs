using System.CommandLine;
using CmdFlow.Data;
using CmdFlow.Models;
// using CmdFlow.Repository;

namespace CmdFlow.Commands;

public static class DeleteCommand
{
    public static Command Build()
    {
        var deleteCmd = new Command("delete", "Delete an exisisting workflow");
        deleteCmd.Aliases.Add("del");

        Argument<string> identifierArg = new("identifier");
        deleteCmd.Arguments.Add(identifierArg);

        deleteCmd.SetAction(res =>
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

            db.Workflows.Remove(wf);
            db.SaveChanges();
            Console.WriteLine($"Deleted workflow: {wf.Name} ({wf.Id})");
        });

        return deleteCmd;
    }
}
