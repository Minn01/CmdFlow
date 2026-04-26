
public class Workflow
{
    public int Id { get; set;} 
    public required string Name { get; set; }
    public List<Step> Steps { get; set; } = new List<Step>();
}