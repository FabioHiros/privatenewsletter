using Newsletter.Features.Articles.Content;
using Newsletter.Kernel.Results;

namespace Newsletter.Tests.Integration;

internal sealed class StubContentExtractor : IArticleContentExtractor
{
    public Task<Result<string>> ExtractAsync(string url, CancellationToken cancellationToken) =>
        Task.FromResult<Result<string>>(Error.Unavailable("Stub.Offline", "Tests never touch the network."));
}
