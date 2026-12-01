using Microsoft.AspNetCore.Mvc;
using Newsletter.Features.Sources.Contracts;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Web;

namespace Newsletter.Features.Sources.Slices.CreateSource;

public sealed class CreateSourceModel(ISender sender) : FeaturePageModel
{
    [BindProperty]
    public CreateSourceForm Form { get; set; } = new();

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        var result = await sender.SendAsync(new CreateSourceCommand(Form.Name, Form.FeedUrl), cancellationToken);
        return result.IsSuccess
            ? RedirectWithNotice("/sources", $"Added '{Form.Name}'.")
            : PageWith(result.Error);
    }
}
