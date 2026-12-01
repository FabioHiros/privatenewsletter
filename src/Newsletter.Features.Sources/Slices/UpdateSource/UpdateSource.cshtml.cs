using Microsoft.AspNetCore.Mvc;
using Newsletter.Features.Sources.Slices.GetSource;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Web;

namespace Newsletter.Features.Sources.Slices.UpdateSource;

public sealed class UpdateSourceModel(ISender sender) : FeaturePageModel
{
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty]
    public UpdateSourceForm Form { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var result = await sender.SendAsync(new GetSourceQuery(Id), cancellationToken);
        if (result.IsFailure)
        {
            return PageWith(result.Error);
        }

        Form = new UpdateSourceForm { Name = result.Value.Name, FeedUrl = result.Value.FeedUrl, IsEnabled = result.Value.IsEnabled };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        var result = await sender.SendAsync(new UpdateSourceCommand(Id, Form.Name, Form.FeedUrl, Form.IsEnabled), cancellationToken);
        return result.IsSuccess
            ? RedirectWithNotice("/sources", $"Saved '{Form.Name}'.")
            : PageWith(result.Error);
    }
}
