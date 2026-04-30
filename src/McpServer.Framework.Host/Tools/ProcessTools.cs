using System;
using System.Diagnostics;
using System.Text;
using McpServer.Framework.Attributes;

namespace McpServer.Framework.Host.Tools
{
    public class ProcessTools
    {
        [McpTool("run_command", "Execute a shell command and return its stdout and stderr output")]
        public string RunCommand(
            [McpParameter("The command to execute")] string command,
            [McpParameter("Working directory for the command", Required = false)] string workingDirectory)
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = $"/c {command}",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                if (!string.IsNullOrEmpty(workingDirectory))
                    psi.WorkingDirectory = workingDirectory;

                using (var process = Process.Start(psi))
                {
                    var stdout = process.StandardOutput.ReadToEnd();
                    var stderr = process.StandardError.ReadToEnd();
                    process.WaitForExit(30000);

                    var sb = new StringBuilder();
                    sb.AppendLine($"Exit Code: {process.ExitCode}");
                    if (!string.IsNullOrWhiteSpace(stdout))
                    {
                        sb.AppendLine("\n--- STDOUT ---");
                        sb.AppendLine(stdout);
                    }
                    if (!string.IsNullOrWhiteSpace(stderr))
                    {
                        sb.AppendLine("\n--- STDERR ---");
                        sb.AppendLine(stderr);
                    }
                    return sb.ToString();
                }
            }
            catch (Exception ex)
            {
                return $"Error executing command: {ex.Message}";
            }
        }

        [McpTool("run_dotnet_build", "Build a .NET project/solution and return the build output")]
        public string RunDotnetBuild(
            [McpParameter("Path to the .sln or .csproj file")] string projectPath,
            [McpParameter("Build configuration (Debug/Release)", Required = false)] string configuration)
        {
            if (string.IsNullOrEmpty(configuration)) configuration = "Debug";

            var command = $"msbuild \"{projectPath}\" /p:Configuration={configuration} /nologo /verbosity:minimal";
            return RunCommand(command, null);
        }
    }
}
