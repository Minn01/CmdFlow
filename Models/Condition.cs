namespace CmdFlow.Models;

public class Condition
{
    public Guid Id { get; set; }

    public Guid StepId { get; set; }
    public Step Step { get; set; } = null!;

    public ConditionType Type { get; set; }

    public required string Value { get; set; }
}
