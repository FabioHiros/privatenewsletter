using Microsoft.AspNetCore.Mvc;
using Newsletter.Features.Telegram.Slices.GetSubscriber;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Web;

namespace Newsletter.Features.Telegram.Slices.UpdateSubscriber;

public sealed class UpdateSubscriberModel(ISender sender) : FeaturePageModel
{
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty]
    public UpdateSubscriberForm Form { get; set; } = new();

    public long ChatId { get; private set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var result = await sender.SendAsync(new GetSubscriberQuery(Id), cancellationToken);
        if (result.IsFailure)
        {
            return PageWith(result.Error);
        }

        ChatId = result.Value.ChatId;
        Form = new UpdateSubscriberForm { Name = result.Value.Name, IsTrusted = result.Value.IsTrusted };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        var result = await sender.SendAsync(new UpdateSubscriberCommand(Id, Form.Name, Form.IsTrusted), cancellationToken);
        return result.IsSuccess
            ? RedirectWithNotice("/subscribers", $"Saved '{Form.Name}'.")
            : PageWith(result.Error);
    }
}
