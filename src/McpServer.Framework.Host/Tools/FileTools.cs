using System.IO;
using System.Linq;
using System.Text;
using McpServer.Framework.Attributes;

namespace McpServer.Framework.Host.Tools
{
    public class FileTools
    {
        [McpTool("read_file", "Read the contents of a file at the specified path")]
        public string ReadFile(
            [McpParameter("Absolute path to the file to read")] string path)
        {
            if (!File.Exists(path))
                return $"Error: File not found: {path}";

            return File.ReadAllText(path);
        }

        [McpTool("read_multiple_files", "Read contents of multiple files. Paths should be separated by semicolons")]
        public string ReadMultipleFiles(
            [McpParameter("Semicolon-separated list of absolute file paths")] string paths)
        {
            var sb = new StringBuilder();
            foreach (var path in paths.Split(';').Select(p => p.Trim()).Where(p => !string.IsNullOrEmpty(p)))
            {
                sb.AppendLine($"--- {path} ---");
                sb.AppendLine(File.Exists(path) ? File.ReadAllText(path) : "Error: File not found");
                sb.AppendLine();
            }
            return sb.ToString();
        }

        [McpTool("list_directory", "List files and directories at the specified path")]
        public string ListDirectory(
            [McpParameter("Absolute path to the directory")] string path,
            [McpParameter("Search pattern (e.g. *.cs)", Required = false)] string pattern)
        {
            if (!Directory.Exists(path))
                return $"Error: Directory not found: {path}";

            if (string.IsNullOrEmpty(pattern)) pattern = "*";

            var sb = new StringBuilder();
            foreach (var dir in Directory.GetDirectories(path))
                sb.AppendLine($"[DIR]  {Path.GetFileName(dir)}");
            foreach (var file in Directory.GetFiles(path, pattern))
                sb.AppendLine($"[FILE] {Path.GetFileName(file)}");

            return sb.ToString();
        }

        [McpTool("search_files", "Search for files matching a pattern recursively")]
        public string SearchFiles(
            [McpParameter("Root directory to search from")] string path,
            [McpParameter("File search pattern (e.g. *.cs)")] string pattern)
        {
            if (!Directory.Exists(path))
                return $"Error: Directory not found: {path}";

            var files = Directory.GetFiles(path, pattern, SearchOption.AllDirectories);
            var sb = new StringBuilder();
            sb.AppendLine($"Found {files.Length} file(s):");
            foreach (var file in files.Take(100))
                sb.AppendLine(file);

            if (files.Length > 100)
                sb.AppendLine($"... and {files.Length - 100} more");

            return sb.ToString();
        }

        [McpTool("get_file_info", "Get metadata about a file (size, dates, attributes)")]
        public string GetFileInfo(
            [McpParameter("Absolute path to the file")] string path)
        {
            if (!File.Exists(path))
                return $"Error: File not found: {path}";

            var info = new FileInfo(path);
            return $"Name: {info.Name}\nSize: {info.Length} bytes\nCreated: {info.CreationTime}\nModified: {info.LastWriteTime}\nReadOnly: {info.IsReadOnly}";
        }
    }
}
