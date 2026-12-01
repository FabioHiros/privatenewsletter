using Microsoft.AspNetCore.Mvc;
using Newsletter.Features.Editions.Contracts;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Web;

namespace Newsletter.Features.Editions.Slices.GetEditionStatus;

public sealed class EditionsModel(ISender sender) : FeaturePageModel
{
    public EditionStatusDto? Status { get; private set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var result = await sender.SendAsync(new GetEditionStatusQuery(), cancellationToken);
        if (result.IsFailure)
        {
            return PageWith(result.Error);
        }

        Status = result.Value;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        var result = await sender.SendAsync(new RequestEditionCommand(), cancellationToken);
        return result.IsSuccess
            ? RedirectWithNotice("/editions", "Edition queued. Refresh in a minute or two to see the result.")
            : PageWith(result.Error);
    }
}
