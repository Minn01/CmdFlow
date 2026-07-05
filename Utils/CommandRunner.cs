using System.Diagnostics;

namespace CmdFlow.Utils;

public static class CommandRunner
{
    public static async Task<int> RunCommand(string command, RunnerContext context)
    {
        // check if on windows or unix
        var isWindows = OperatingSystem.IsWindows();

        var process = new Process();
        process.StartInfo = new ProcessStartInfo
        {
            // to figure out which shell to use
            FileName = isWindows ? "cmd.exe" : "/bin/bash",
            Arguments = isWindows ? $"/c {command}" : $"-c \"{command}\"",

            // redirect output and error to console
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = false
        };

        process.OutputDataReceived += (_, e) =>
        {
            if (e.Data != null)
                Console.WriteLine(e.Data);
        };

        process.ErrorDataReceived += (_, e) =>
        {
            if (e.Data != null)
                Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(e.Data);
            Console.ResetColor();
        };

        process.Start();

        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        await process.WaitForExitAsync();
        return process.ExitCode;
    }
}
