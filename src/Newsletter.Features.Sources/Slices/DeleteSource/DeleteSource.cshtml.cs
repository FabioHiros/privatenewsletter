using Microsoft.AspNetCore.Mvc;
using Newsletter.Features.Sources.Contracts;
using Newsletter.Features.Sources.Slices.GetSource;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Web;

namespace Newsletter.Features.Sources.Slices.DeleteSource;

public sealed class DeleteSourceModel(ISender sender) : FeaturePageModel
{
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    public SourceDto? Source { get; private set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var result = await sender.SendAsync(new GetSourceQuery(Id), cancellationToken);
        if (result.IsFailure)
        {
            return PageWith(result.Error);
        }

        Source = result.Value;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        var result = await sender.SendAsync(new DeleteSourceCommand(Id), cancellationToken);
        return result.IsSuccess
            ? RedirectWithNotice("/sources", "Source deleted.")
            : PageWith(result.Error);
    }
}
