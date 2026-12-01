using Newsletter.Kernel.Results;

namespace Newsletter.Features.Articles.Content;

internal interface IArticleContentExtractor
{
    Task<Result<string>> ExtractAsync(string url, CancellationToken cancellationToken);
}
