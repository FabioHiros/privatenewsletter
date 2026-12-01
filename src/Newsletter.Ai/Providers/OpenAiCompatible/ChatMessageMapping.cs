using Newsletter.Ai.Abstractions;
using OpenAI.Chat;

namespace Newsletter.Ai.Providers.OpenAiCompatible;

internal static class ChatMessageMapping
{
    public static ChatMessage ToChatMessage(this AiMessage message) => message.Role switch
    {
        AiRole.System => new SystemChatMessage(message.Text),
        AiRole.User => new UserChatMessage(message.Text),
        AiRole.Assistant when message.ToolCalls.Count > 0 => new AssistantChatMessage(message.ToolCalls.Select(ToChatToolCall)),
        AiRole.Assistant => new AssistantChatMessage(message.Text),
        AiRole.Tool => new ToolChatMessage(message.ToolCallId, message.Text),
        _ => throw new ArgumentOutOfRangeException(nameof(message), message.Role, "Unknown chat role."),
    };

    public static ChatTool ToChatTool(this AiToolDefinition tool) =>
        ChatTool.CreateFunctionTool(tool.Name, tool.Description, BinaryData.FromString(tool.ParametersSchema));

    public static AiToolCall ToAiToolCall(this ChatToolCall call) =>
        new(call.Id, call.FunctionName, call.FunctionArguments.ToString());

    private static ChatToolCall ToChatToolCall(AiToolCall call) =>
        ChatToolCall.CreateFunctionToolCall(call.Id, call.Name, BinaryData.FromString(call.Arguments));
}
