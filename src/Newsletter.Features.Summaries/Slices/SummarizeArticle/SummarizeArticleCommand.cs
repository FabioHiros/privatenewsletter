using Newsletter.Features.Articles.Contracts;
using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Summaries.Slices.SummarizeArticle;

internal sealed record SummarizeArticleCommand(ArticleDto Article) : ICommand<Guid>;
