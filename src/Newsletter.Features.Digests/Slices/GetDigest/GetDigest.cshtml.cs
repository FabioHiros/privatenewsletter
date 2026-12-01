using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newsletter.Features.Digests.Contracts;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Web;

namespace Newsletter.Features.Digests.Slices.GetDigest;

[AllowAnonymous]
public sealed class GetDigestModel(ISender sender) : FeaturePageModel
{
    [BindProperty(SupportsGet = true)]
    public Guid? Id { get; set; }

    public DigestDto? Digest { get; private set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var result = await sender.SendAsync(new GetDigestQuery(Id), cancellationToken);
        if (result.IsSuccess)
        {
            Digest = result.Value;
            return Page();
        }

        return Id is null ? Page() : PageWith(result.Error);
    }
}
