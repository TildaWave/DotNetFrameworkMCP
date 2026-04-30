namespace McpServer.Framework.Host
{
    class Program
    {
        static void Main(string[] args)
        {
            new McpServerHost()
                .WithName("dotnet-framework-mcp")
                .WithVersion("1.0.0")
                .WithTools(new Tools.FileTools())
                .WithTools(new Tools.ErrorTools())
                .WithTools(new Tools.ProcessTools())
                .Run();
        }
    }
}
