using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirBnB.Dtos.AccountDtos;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Controllers
{
    // Sisteme yalnızca admin giriş yapar (müşteri/ev sahibi üyeliği yok).
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly IAdminService _adminService;
        private readonly IStringLocalizer<SharedResource> _l;

        public AccountController(IAdminService adminService, IStringLocalizer<SharedResource> localizer)
        {
            _adminService = adminService;
            _l = localizer;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl)
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Dashboard");
            return View(new LoginDto { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            var admin = await _adminService.ValidateCredentialsAsync(dto.UserName, dto.Password);
            if (admin == null)
            {
                ModelState.AddModelError(string.Empty, _l["Kullanıcı adı veya şifre hatalı."]);
                return View(dto);
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, admin.AdminId),
                new(ClaimTypes.Name, admin.UserName),
                new("FullName", admin.FullName ?? admin.UserName),
                new(ClaimTypes.Role, "Admin")
            };
            var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
                new AuthenticationProperties { IsPersistent = dto.RememberMe });

            if (!string.IsNullOrEmpty(dto.ReturnUrl) && Url.IsLocalUrl(dto.ReturnUrl)) return LocalRedirect(dto.ReturnUrl);
            return RedirectToAction("Index", "Dashboard");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
    }
}
