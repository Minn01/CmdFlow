namespace CmdFlow.Models;

public class Requirement
{
    public Guid Id { get; set; }

    public Guid StepId { get; set; }
    public Step Step { get; set; } = null!;

    public RequirementType Type { get; set; }

    public required string Value { get; set; }
}
