using System.CommandLine;
using System.Reflection;

namespace CmdFlow.Commands;

public static class VersionController
{
    public static Option Build()
    {
        var versionOpt = new Option<bool>(name: "--version");
        versionOpt.Aliases.Add("-v");
        versionOpt.Description = "Show CmdFlow version";

        return versionOpt;
    }

    public static Func<ParseResult, Task> VersionHandler()
    {
        return async res =>
        {
            var attr = typeof(Program).Assembly
                        .GetCustomAttribute<AssemblyInformationalVersionAttribute>();

            var ver = attr?.InformationalVersion ?? "unknown";

            // Remove git hash if present (everything after +)
            ver = ver.Split('+')[0];

            Console.WriteLine($"CmdFlow v{ver}");
            await Task.CompletedTask;
        };
    }
}
