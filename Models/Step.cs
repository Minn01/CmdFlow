namespace CmdFlow.Models;


public class Step
{
    public Guid Id { get; set; }

    public Guid WorkflowId { get; set; }
    public Workflow Workflow { get; set; } = null!;

    public string? Name { get; set; }
    public required string Command { get; set; }
    public int Order { get; set; }
    public int? DelayMs { get; set; }

    public string? WorkingDirectory { get; set; }
    public bool ContinueOnError { get; set; }
}
