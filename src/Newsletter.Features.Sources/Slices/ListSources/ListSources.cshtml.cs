using Microsoft.AspNetCore.Mvc;
using Newsletter.Features.Sources.Contracts;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Web;

namespace Newsletter.Features.Sources.Slices.ListSources;

public sealed class ListSourcesModel(ISender sender) : FeaturePageModel
{
    public IReadOnlyList<SourceDto> Sources { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var result = await sender.SendAsync(new ListSourcesQuery(EnabledOnly: false), cancellationToken);
        if (result.IsFailure)
        {
            return PageWith(result.Error);
        }

        Sources = result.Value;
        return Page();
    }
}
