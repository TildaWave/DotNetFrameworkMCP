using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using McpServer.Framework.Attributes;
using Newtonsoft.Json.Linq;

namespace McpServer.Framework.Tools
{
    public class ToolRegistration
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public JObject InputSchema { get; set; }
        public MethodInfo Method { get; set; }
        public object Instance { get; set; }
    }

    public class ToolRegistry
    {
        private readonly Dictionary<string, ToolRegistration> _tools = new Dictionary<string, ToolRegistration>();

        public void RegisterToolsFrom(object instance)
        {
            var type = instance.GetType();
            foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance))
            {
                var attr = method.GetCustomAttribute<McpToolAttribute>();
                if (attr == null) continue;

                var schema = BuildSchema(method);
                _tools[attr.Name] = new ToolRegistration
                {
                    Name = attr.Name,
                    Description = attr.Description,
                    InputSchema = schema,
                    Method = method,
                    Instance = instance
                };
            }
        }

        public IEnumerable<ToolRegistration> GetAll() => _tools.Values;

        public ToolRegistration Get(string name)
        {
            _tools.TryGetValue(name, out var tool);
            return tool;
        }

        public string Invoke(string name, JObject arguments)
        {
            var tool = Get(name);
            if (tool == null) throw new Exception($"Tool '{name}' not found");

            var parameters = tool.Method.GetParameters();
            var args = new object[parameters.Length];

            for (int i = 0; i < parameters.Length; i++)
            {
                var param = parameters[i];
                var token = arguments[param.Name];
                if (token != null)
                    args[i] = token.ToObject(param.ParameterType);
                else if (param.HasDefaultValue)
                    args[i] = param.DefaultValue;
                else
                    args[i] = param.ParameterType.IsValueType ? Activator.CreateInstance(param.ParameterType) : null;
            }

            var result = tool.Method.Invoke(tool.Instance, args);
            return result?.ToString() ?? "";
        }

        private JObject BuildSchema(MethodInfo method)
        {
            var properties = new JObject();
            var required = new JArray();

            foreach (var param in method.GetParameters())
            {
                var paramAttr = param.GetCustomAttribute<McpParameterAttribute>();
                var prop = new JObject { ["type"] = GetJsonType(param.ParameterType) };
                if (paramAttr != null)
                {
                    prop["description"] = paramAttr.Description;
                    if (paramAttr.Required) required.Add(param.Name);
                }
                else
                {
                    required.Add(param.Name);
                }
                properties[param.Name] = prop;
            }

            return new JObject
            {
                ["type"] = "object",
                ["properties"] = properties,
                ["required"] = required
            };
        }

        private string GetJsonType(Type type)
        {
            if (type == typeof(string)) return "string";
            if (type == typeof(int) || type == typeof(long) || type == typeof(double) || type == typeof(float)) return "number";
            if (type == typeof(bool)) return "boolean";
            return "string";
        }
    }
}
