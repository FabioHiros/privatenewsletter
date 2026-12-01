using Microsoft.AspNetCore.Mvc;
using Newsletter.Features.Telegram.Slices.GetSubscriber;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Web;

namespace Newsletter.Features.Telegram.Slices.DeleteSubscriber;

public sealed class DeleteSubscriberModel(ISender sender) : FeaturePageModel
{
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    public string Name { get; private set; } = string.Empty;

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var result = await sender.SendAsync(new GetSubscriberQuery(Id), cancellationToken);
        if (result.IsFailure)
        {
            return PageWith(result.Error);
        }

        Name = result.Value.Name;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        var result = await sender.SendAsync(new DeleteSubscriberCommand(Id), cancellationToken);
        return result.IsSuccess
            ? RedirectWithNotice("/subscribers", "Subscriber removed.")
            : PageWith(result.Error);
    }
}
