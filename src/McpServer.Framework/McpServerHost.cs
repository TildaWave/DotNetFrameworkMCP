using System;
using System.IO;
using McpServer.Framework.Protocol;
using McpServer.Framework.Tools;
using Newtonsoft.Json;

namespace McpServer.Framework
{
    public class McpServerHost
    {
        private readonly ToolRegistry _registry = new ToolRegistry();
        private string _serverName = "McpServer.Framework";
        private string _serverVersion = "1.0.0";

        public McpServerHost WithName(string name)
        {
            _serverName = name;
            return this;
        }

        public McpServerHost WithVersion(string version)
        {
            _serverVersion = version;
            return this;
        }

        public McpServerHost WithTools(object toolInstance)
        {
            _registry.RegisterToolsFrom(toolInstance);
            return this;
        }

        public void Run()
        {
            Run(Console.In, Console.Out);
        }

        public void Run(TextReader input, TextWriter output)
        {
            var handler = new McpProtocolHandler(_registry, _serverName, _serverVersion);
            string line;

            while ((line = input.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                try
                {
                    var request = JsonConvert.DeserializeObject<JsonRpcRequest>(line);
                    var response = handler.Handle(request);
                    if (response == null) continue;

                    output.WriteLine(JsonConvert.SerializeObject(response, Formatting.None));
                    output.Flush();
                }
                catch (Exception ex)
                {
                    var error = new JsonRpcResponse
                    {
                        Error = new JsonRpcError { Code = -32700, Message = "Parse error: " + ex.Message }
                    };
                    output.WriteLine(JsonConvert.SerializeObject(error, Formatting.None));
                    output.Flush();
                }
            }
        }
    }
}
