using System.Text.Json.Nodes;
using Newsletter.Ai.Abstractions;

namespace Newsletter.Features.Assistant.Tools;

internal sealed class ToolDefinitionBuilder(string name, string description)
{
    private readonly JsonObject _properties = [];
    private readonly JsonArray _required = [];

    public ToolDefinitionBuilder RequiredText(string parameter, string meaning) => Add(parameter, "string", meaning, required: true);

    public ToolDefinitionBuilder OptionalText(string parameter, string meaning) => Add(parameter, "string", meaning, required: false);

    public ToolDefinitionBuilder OptionalNumber(string parameter, string meaning) => Add(parameter, "integer", meaning, required: false);

    public AiToolDefinition Build()
    {
        var schema = new JsonObject
        {
            ["type"] = "object",
            ["properties"] = _properties.DeepClone(),
            ["required"] = _required.DeepClone(),
        };
        return new AiToolDefinition(name, description, schema.ToJsonString());
    }

    private ToolDefinitionBuilder Add(string parameter, string type, string meaning, bool required)
    {
        _properties[parameter] = new JsonObject { ["type"] = type, ["description"] = meaning };
        if (required)
        {
            _required.Add(parameter);
        }

        return this;
    }
}
