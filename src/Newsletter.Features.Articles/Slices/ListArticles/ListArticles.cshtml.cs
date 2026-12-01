using Microsoft.AspNetCore.Mvc;
using Newsletter.Features.Articles.Contracts;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Web;

namespace Newsletter.Features.Articles.Slices.ListArticles;

public sealed class ListArticlesModel(ISender sender, TimeProvider time) : FeaturePageModel
{
    private const int DaysShown = 3;

    public IReadOnlyList<ArticleDto> Articles { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var since = time.GetUtcNow().AddDays(-DaysShown);
        var result = await sender.SendAsync(new ListArticlesQuery(since), cancellationToken);
        if (result.IsFailure)
        {
            return PageWith(result.Error);
        }

        Articles = result.Value;
        return Page();
    }
}
