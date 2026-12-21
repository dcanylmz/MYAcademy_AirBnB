using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirBnB.Localization;

namespace MYAcademy_AirBnB.Controllers
{
    // Üst menüden dil değiştirme. Seçim cookie'ye yazılır; böylece sayfa geçişlerinde korunur.
    [AllowAnonymous]
    public class LanguageController : Controller
    {
        public IActionResult Change(string culture, string? returnUrl)
        {
            if (!LocalizationExtensions.SupportedLanguages.Contains(culture)) culture = "tr";

            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1), IsEssential = true, SameSite = SameSiteMode.Lax });

            return !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? LocalRedirect(returnUrl)
                : RedirectToAction("Index", "Home");
        }
    }
}
