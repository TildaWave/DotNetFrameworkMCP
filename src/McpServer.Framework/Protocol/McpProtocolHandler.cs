using System;
using McpServer.Framework.Tools;
using Newtonsoft.Json.Linq;

namespace McpServer.Framework.Protocol
{
    public class McpProtocolHandler
    {
        private const string ProtocolVersion = "2024-11-05";
        private readonly ToolRegistry _registry;
        private readonly string _serverName;
        private readonly string _serverVersion;

        public McpProtocolHandler(ToolRegistry registry, string serverName, string serverVersion)
        {
            _registry = registry;
            _serverName = serverName;
            _serverVersion = serverVersion;
        }

        public JsonRpcResponse Handle(JsonRpcRequest request)
        {
            if (request.Id == null) return null; // notification, no response

            switch (request.Method)
            {
                case "initialize":
                    return Success(request.Id, new JObject
                    {
                        ["protocolVersion"] = ProtocolVersion,
                        ["capabilities"] = new JObject
                        {
                            ["tools"] = new JObject { ["listChanged"] = false }
                        },
                        ["serverInfo"] = new JObject
                        {
                            ["name"] = _serverName,
                            ["version"] = _serverVersion
                        }
                    });

                case "notifications/initialized":
                    return null;

                case "tools/list":
                    return HandleToolsList(request.Id);

                case "tools/call":
                    return HandleToolCall(request.Id, request.Params);

                case "ping":
                    return Success(request.Id, new JObject());

                default:
                    return Error(request.Id, -32601, $"Method not found: {request.Method}");
            }
        }

        private JsonRpcResponse HandleToolsList(JToken id)
        {
            var tools = new JArray();
            foreach (var tool in _registry.GetAll())
            {
                tools.Add(new JObject
                {
                    ["name"] = tool.Name,
                    ["description"] = tool.Description,
                    ["inputSchema"] = tool.InputSchema
                });
            }
            return Success(id, new JObject { ["tools"] = tools });
        }

        private JsonRpcResponse HandleToolCall(JToken id, JObject parameters)
        {
            var toolName = parameters?["name"]?.ToString();
            if (string.IsNullOrEmpty(toolName))
                return Error(id, -32602, "Missing tool name");

            var tool = _registry.Get(toolName);
            if (tool == null)
                return Error(id, -32602, $"Unknown tool: {toolName}");

            try
            {
                var args = parameters["arguments"] as JObject ?? new JObject();
                var result = _registry.Invoke(toolName, args);
                return Success(id, new JObject
                {
                    ["content"] = new JArray
                    {
                        new JObject
                        {
                            ["type"] = "text",
                            ["text"] = result
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                var message = ex.InnerException?.Message ?? ex.Message;
                return Success(id, new JObject
                {
                    ["content"] = new JArray
                    {
                        new JObject
                        {
                            ["type"] = "text",
                            ["text"] = $"Error: {message}"
                        }
                    },
                    ["isError"] = true
                });
            }
        }

        private JsonRpcResponse Success(JToken id, JToken result)
        {
            return new JsonRpcResponse { Id = id, Result = result };
        }

        private JsonRpcResponse Error(JToken id, int code, string message)
        {
            return new JsonRpcResponse { Id = id, Error = new JsonRpcError { Code = code, Message = message } };
        }
    }
}
