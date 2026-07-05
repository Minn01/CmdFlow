namespace CmdFlow.Models;

public class Variable
{
    public Guid Id { get; set; }

    public Guid WorkflowId { get; set; }
    public Workflow Workflow { get; set; } = null!;

    public required string Name { get; set; }

    public required string Value { get; set; }
}
