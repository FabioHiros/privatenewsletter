using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Web;

namespace Newsletter.Features.Access.Slices.SignIn;

[AllowAnonymous]
public sealed class SignInModel(ISender sender) : FeaturePageModel
{
    [BindProperty]
    public SignInForm Form { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        var result = await sender.SendAsync(new VerifyCredentialsQuery(Form.Name, Form.Password), cancellationToken);
        if (result.IsFailure)
        {
            return PageWith(result.Error);
        }

        await HttpContext.SignInAsync(result.Value, new AuthenticationProperties { IsPersistent = true });
        return LocalRedirect(Url.IsLocalUrl(ReturnUrl) ? ReturnUrl : "/");
    }
}
