using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Newsletter.Kernel.Web;

namespace Newsletter.Features.Access.Slices.SignOut;

public sealed class SignOutModel : FeaturePageModel
{
    public async Task<IActionResult> OnPostAsync()
    {
        await HttpContext.SignOutAsync();
        return LocalRedirect("/signin");
    }
}
