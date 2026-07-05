namespace CmdFlow.Utils;

public class RunnerContext
{
    public string CurrentDirectory { get; set; }
    public Dictionary<string, string> Environment { get; } = new();

    public RunnerContext()
    {
        CurrentDirectory = Directory.GetCurrentDirectory();
    }
}