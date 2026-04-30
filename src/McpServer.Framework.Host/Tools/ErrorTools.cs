using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using McpServer.Framework.Attributes;

namespace McpServer.Framework.Host.Tools
{
    public class ErrorTools
    {
        [McpTool("analyze_stack_trace", "Parse and analyze a .NET stack trace, extracting file locations and method calls")]
        public string AnalyzeStackTrace(
            [McpParameter("The full stack trace text to analyze")] string stackTrace)
        {
            var sb = new StringBuilder();
            var lines = stackTrace.Split('\n');
            var framePattern = new Regex(@"at (.+?)( in (.+?):line (\d+))?$");

            sb.AppendLine("Stack Trace Analysis:");
            sb.AppendLine("=====================");

            int frame = 0;
            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                var match = framePattern.Match(trimmed);
                if (match.Success)
                {
                    frame++;
                    sb.AppendLine($"\nFrame #{frame}:");
                    sb.AppendLine($"  Method: {match.Groups[1].Value}");
                    if (match.Groups[3].Success)
                    {
                        sb.AppendLine($"  File:   {match.Groups[3].Value}");
                        sb.AppendLine($"  Line:   {match.Groups[4].Value}");
                    }
                }
                else if (trimmed.Contains("Exception"))
                {
                    sb.AppendLine($"\nException: {trimmed}");
                }
            }

            sb.AppendLine($"\nTotal frames: {frame}");
            return sb.ToString();
        }

        [McpTool("read_error_log", "Read and parse an error/log file, optionally filtering by severity")]
        public string ReadErrorLog(
            [McpParameter("Path to the log file")] string path,
            [McpParameter("Filter by level: ERROR, WARN, INFO, or empty for all", Required = false)] string level)
        {
            if (!File.Exists(path))
                return $"Error: File not found: {path}";

            var content = File.ReadAllText(path);
            if (string.IsNullOrEmpty(level))
                return content;

            var sb = new StringBuilder();
            foreach (var line in content.Split('\n'))
            {
                if (line.ToUpperInvariant().Contains(level.ToUpperInvariant()))
                    sb.AppendLine(line);
            }
            return sb.Length > 0 ? sb.ToString() : $"No entries found with level: {level}";
        }

        [McpTool("parse_build_output", "Parse MSBuild/compiler output and extract errors and warnings")]
        public string ParseBuildOutput(
            [McpParameter("The build output text to parse")] string buildOutput)
        {
            var sb = new StringBuilder();
            var errorPattern = new Regex(@"(.+?)\((\d+),(\d+)\):\s*(error|warning)\s+(\w+):\s*(.+)");
            int errors = 0, warnings = 0;

            foreach (var line in buildOutput.Split('\n'))
            {
                var match = errorPattern.Match(line.Trim());
                if (match.Success)
                {
                    var severity = match.Groups[4].Value;
                    if (severity == "error") errors++;
                    else warnings++;

                    sb.AppendLine($"[{severity.ToUpper()}] {match.Groups[5].Value}: {match.Groups[6].Value}");
                    sb.AppendLine($"  File: {match.Groups[1].Value} (Line {match.Groups[2].Value}, Col {match.Groups[3].Value})");
                    sb.AppendLine();
                }
            }

            sb.Insert(0, $"Build Results: {errors} error(s), {warnings} warning(s)\n\n");
            return sb.ToString();
        }
    }
}
