using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Web;

namespace Newsletter.Features.Access.Slices.HashPassword;

[AllowAnonymous]
public sealed class HashPasswordModel(ISender sender) : FeaturePageModel
{
    [BindProperty]
    public HashPasswordForm Form { get; set; } = new();

    public string? Hash { get; private set; }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        var signedIn = User.Identity?.IsAuthenticated == true;
        var result = await sender.SendAsync(new HashPasswordQuery(Form.Password, signedIn), cancellationToken);
        if (result.IsFailure)
        {
            return PageWith(result.Error);
        }

        Hash = result.Value;
        return Page();
    }
}
