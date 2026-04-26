public class Step
{
    public int Id { get; set; }
    public int WorkflowId { get; set; }
    public required string? Name { get; set; }
    public required string Command { get; set; }
    public int OrderNum { get; set; }
    public int? Delay { get; set; }
}