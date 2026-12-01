using Microsoft.AspNetCore.Mvc;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Web;

namespace Newsletter.Features.Telegram.Slices.ListSubscribers;

public sealed class ListSubscribersModel(ISender sender) : FeaturePageModel
{
    internal SubscribersOverview Overview { get; private set; } = new([], BotEnabled: false);

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var result = await sender.SendAsync(new ListSubscribersQuery(), cancellationToken);
        if (result.IsFailure)
        {
            return PageWith(result.Error);
        }

        Overview = result.Value;
        return Page();
    }
}
