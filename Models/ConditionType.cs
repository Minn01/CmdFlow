namespace CmdFlow.Models;

public enum ConditionType
{
    FileExists,
    FileNotExists,
    EnvironmentVariable,
    OperatingSystem,
    PreviousStepSucceeded
}
