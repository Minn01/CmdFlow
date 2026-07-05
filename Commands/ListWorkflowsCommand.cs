using System.CommandLine;
using CmdFlow.Data;
using CmdFlow.Models;
namespace CmdFlow.Commands;

public static class ListWorkFlowsCommand
{
    public static Command Build()
    {
        var listCmd = new Command("list", "List all workflows");
        listCmd.Aliases.Add("ls");
        Argument<string> workflowName = new("workflowName");
        workflowName.Arity = ArgumentArity.ZeroOrOne;
        listCmd.Arguments.Add(workflowName);
        Option<bool> longOpt = new("--long")
        {
            Description = "List all workflows with their description"
        };
        longOpt.Aliases.Add("-l");
        listCmd.Options.Add(longOpt);
        listCmd.SetAction(res =>
        {
            using var db = DbFactory.Create();
            Workflow[] workflows = [.. db.Workflows];
            var longOptVal = res.GetValue<bool>(longOpt);
            if (workflows.Length == 0)
            {
                Console.WriteLine("No workflows found...");
                return;
            }

            string? wfName = res.GetValue<string>(workflowName);
            if (string.IsNullOrEmpty(wfName))
            {
                // condition for listing all workflows
                if (longOptVal)
                {
                    PrintTable(
                        ["ID", "NAME", "DESCRIPTION"],
                        workflows.Select(wf => new[] { wf.Id.ToString(), wf.Name, wf.Description ?? "" })
                    );
                }
                else
                {
                    PrintTable(
                        ["ID", "NAME"],
                        workflows.Select(wf => new[] { wf.Id.ToString(), wf.Name })
                    );
                }
            }
            else
            {
                // condition for listing all steps in a workflow
                Workflow? wf = workflows.FirstOrDefault(wf => wf.Name == wfName);
                if (wf == null)
                {
                    Console.WriteLine($"Workflow with the name {wfName} doesn't exist...");
                    return;
                }
                Step[] stepsInWf = [.. db.Steps.Where(s => s.WorkflowId == wf.Id).OrderBy(s => s.Order)];
                if (stepsInWf.Length == 0)
                {
                    Console.WriteLine($"No steps found in workflow: {wfName}");
                    return;
                }

                if (longOptVal)
                {
                    PrintTable(
                        ["STEP", "NAME", "COMMAND", "DELAY"],
                        stepsInWf.Select(step => new[]
                        {
                            $"#{step.Order + 1}",
                            step.Name ?? "-",
                            step.Command,
                            $"{step.DelayMs}s"
                        })
                    );
                }
                else
                {
                    PrintTable(
                        ["STEP", "NAME", "COMMAND"],
                        stepsInWf.Select(step => new[]
                        {
                            $"#{step.Order + 1}",
                            step.Name ?? "-",
                            step.Command
                        })
                    );
                }
            }
        });
        return listCmd;
    }

    private static void PrintTable(string[] headers, IEnumerable<string[]> rows)
    {
        var rowList = rows.ToList();
        int cols = headers.Length;
        int[] widths = new int[cols];

        for (int i = 0; i < cols; i++)
        {
            widths[i] = headers[i].Length;
        }

        foreach (var row in rowList)
        {
            for (int i = 0; i < cols; i++)
            {
                if (row[i].Length > widths[i])
                    widths[i] = row[i].Length;
            }
        }

        void PrintRow(string[] cells)
        {
            var padded = cells.Select((c, i) =>
            {
                if (c == "-")
                {
                    int totalPad = widths[i] - c.Length;
                    int left = totalPad / 2;
                    int right = totalPad - left;
                    return new string(' ', left) + c + new string(' ', right);
                }
                return c.PadRight(widths[i]);
            });
            Console.WriteLine("| " + string.Join(" | ", padded) + " |");
        }

        void PrintSeparator()
        {
            var segments = widths.Select(w => new string('-', w + 2));
            Console.WriteLine("+" + string.Join("+", segments) + "+");
        }

        PrintSeparator();
        PrintRow(headers);
        PrintSeparator();
        foreach (var row in rowList)
        {
            PrintRow(row);
        }
        PrintSeparator();
    }
}
