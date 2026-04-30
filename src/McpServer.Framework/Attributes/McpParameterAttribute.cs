using System;

namespace McpServer.Framework.Attributes
{
    [AttributeUsage(AttributeTargets.Parameter)]
    public class McpParameterAttribute : Attribute
    {
        public string Description { get; }
        public bool Required { get; set; } = true;

        public McpParameterAttribute(string description)
        {
            Description = description;
        }
    }
}
