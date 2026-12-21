using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirBnB.Localization;

namespace MYAcademy_AirBnB.Controllers.Base
{
    // Admin controller'larının ortak tabanı.
    // Yetkilendirme Program.cs'teki global AuthorizeFilter ile sağlanır (giriş yapmayan admin sayfalarını göremez).
    public abstract class AdminControllerBase : Controller
    {
        protected AdminControllerBase(IStringLocalizer<SharedResource> localizer)
        {
            L = localizer;
        }

        protected IStringLocalizer<SharedResource> L { get; }

        // Bir sonraki sayfada gösterilecek bildirim (layout'taki toast)
        protected void Notify(string message, string type = "success")
        {
            TempData["NotifyMessage"] = message;
            TempData["NotifyType"] = type;
        }

        protected void AddErrors(IEnumerable<string> errors)
        {
            foreach (var e in errors) ModelState.AddModelError(string.Empty, e);
        }
    }
}
