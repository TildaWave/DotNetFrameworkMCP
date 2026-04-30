# .NET Framework MCP Server

A Model Context Protocol (MCP) server built on .NET Framework 4.8. Provides tools for reading code, analyzing stack traces/errors, and executing commands — all accessible from VS Code, Claude Desktop, or any MCP-compatible client.

## Features

| Tool | Description |
|------|-------------|
| `read_file` | Read contents of a file |
| `read_multiple_files` | Read multiple files at once |
| `list_directory` | List files and directories |
| `search_files` | Recursively search for files by pattern |
| `get_file_info` | Get file metadata |
| `analyze_stack_trace` | Parse .NET stack traces into structured output |
| `read_error_log` | Read and filter log files by severity |
| `parse_build_output` | Extract errors/warnings from MSBuild output |
| `run_command` | Execute a shell command and capture output |
| `run_dotnet_build` | Build a .NET project and return results |

## Prerequisites

- .NET Framework 4.8 SDK
- Visual Studio 2019+ or MSBuild

## Build

```bash
nuget restore DotNetFrameworkMCP.sln
msbuild DotNetFrameworkMCP.sln /p:Configuration=Release
```

## VS Code Configuration

Add to your VS Code `settings.json` or `.vscode/mcp.json`:

```json
{
  "mcpServers": {
    "dotnet-framework-mcp": {
      "command": "c:/Projects/DotNetFrameworkMCP/src/McpServer.Framework.Host/bin/Release/McpServer.Framework.Host.exe",
      "args": []
    }
  }
}
```

## Claude Desktop Configuration

Add to `%APPDATA%\Claude\claude_desktop_config.json`:

```json
{
  "mcpServers": {
    "dotnet-framework-mcp": {
      "command": "C:\\Projects\\DotNetFrameworkMCP\\src\\McpServer.Framework.Host\\bin\\Release\\McpServer.Framework.Host.exe"
    }
  }
}
```

## Adding Custom Tools

Create a class with methods decorated with `[McpTool]`:

```csharp
using McpServer.Framework.Attributes;

public class MyTools
{
    [McpTool("my_tool", "Description of what it does")]
    public string MyTool(
        [McpParameter("Description of param")] string input)
    {
        return "result";
    }
}
```

Register it in `Program.cs`:

```csharp
new McpServerHost()
    .WithName("my-server")
    .WithVersion("1.0.0")
    .WithTools(new MyTools())
    .Run();
```

## Protocol

This server implements the [Model Context Protocol](https://modelcontextprotocol.io/) specification (version 2024-11-05) over stdio transport using JSON-RPC 2.0.

## License

MIT
