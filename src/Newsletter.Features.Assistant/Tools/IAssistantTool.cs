using Newsletter.Ai.Abstractions;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Assistant.Tools;

internal interface IAssistantTool
{
    AiToolDefinition Definition { get; }

    Task<Result<string>> InvokeAsync(ToolArguments arguments, CancellationToken cancellationToken);
}
