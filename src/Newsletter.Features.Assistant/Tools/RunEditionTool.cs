using Newsletter.Ai.Abstractions;
using Newsletter.Features.Editions.Contracts;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Assistant.Tools;

internal sealed class RunEditionTool(ISender sender) : IAssistantTool
{
    public AiToolDefinition Definition { get; } = new ToolDefinitionBuilder(
        "run_edition",
        "Fetch the news from every source now and publish a new digest to all subscribers. Takes a few minutes.").Build();

    public async Task<Result<string>> InvokeAsync(ToolArguments arguments, CancellationToken cancellationToken)
    {
        var queued = await sender.SendAsync(new RequestEditionCommand(), cancellationToken);
        return queued.Map(_ => "A new edition is queued. The digest is sent to every subscriber when it is ready.");
    }
}
