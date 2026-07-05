namespace CmdFlow.Models;

public class Workflow
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public List<Step> Steps { get; set; } = new();

    // fields for later registry versions

    // public string? Version { get; set; }
    // public string? Author { get; set; }
}
