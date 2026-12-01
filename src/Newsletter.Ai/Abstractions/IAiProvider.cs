using Newsletter.Kernel.Results;

namespace Newsletter.Ai.Abstractions;

public interface IAiProvider
{
    string Name { get; }

    Task<Result<AiCompletion>> CompleteAsync(AiRequest request, CancellationToken cancellationToken);

    Task<Result<AiReply>> ChatAsync(AiChat chat, CancellationToken cancellationToken);
}
