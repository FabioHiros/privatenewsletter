using Microsoft.AspNetCore.Mvc;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Web;

namespace Newsletter.Features.Telegram.Slices.CreateSubscriber;

public sealed class CreateSubscriberModel(ISender sender) : FeaturePageModel
{
    [BindProperty]
    public CreateSubscriberForm Form { get; set; } = new();

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        var result = await sender.SendAsync(new CreateSubscriberCommand(Form.ChatId, Form.Name, Form.IsTrusted), cancellationToken);
        return result.IsSuccess
            ? RedirectWithNotice("/subscribers", $"Subscribed '{Form.Name}'.")
            : PageWith(result.Error);
    }
}
