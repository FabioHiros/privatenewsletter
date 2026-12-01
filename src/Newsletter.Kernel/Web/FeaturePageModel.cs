using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newsletter.Kernel.Results;

namespace Newsletter.Kernel.Web;

public abstract class FeaturePageModel : PageModel
{
    protected IActionResult PageWith(Error error)
    {
        if (error.Kind == ErrorKind.NotFound)
        {
            return NotFound();
        }

        ModelState.AddModelError(string.Empty, error.Message);
        return Page();
    }

    protected IActionResult RedirectWithNotice(string pageUrl, string notice)
    {
        TempData["Notice"] = notice;
        return LocalRedirect(pageUrl);
    }
}
