namespace CmdFlow.Models;

public class WorkflowRun
{
    public Guid Id { get; set; }

    public Guid WorkflowId { get; set; }

    public DateTime StartedAt { get; set; }

    public DateTime? FinishedAt { get; set; }

    public bool Success { get; set; }
}
