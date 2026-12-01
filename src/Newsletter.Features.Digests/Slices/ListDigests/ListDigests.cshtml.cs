using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Web;

namespace Newsletter.Features.Digests.Slices.ListDigests;

[AllowAnonymous]
public sealed class ListDigestsModel(ISender sender) : FeaturePageModel
{
    private const int ArchiveSize = 60;

    internal IReadOnlyList<DigestHeadline> Digests { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var result = await sender.SendAsync(new ListDigestsQuery(ArchiveSize), cancellationToken);
        if (result.IsFailure)
        {
            return PageWith(result.Error);
        }

        Digests = result.Value;
        return Page();
    }
}
