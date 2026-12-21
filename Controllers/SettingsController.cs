using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirBnB.Controllers.Base;
using MYAcademy_AirBnB.Data;
using MYAcademy_AirBnB.Dtos.AccountDtos;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Controllers
{
    public class SettingsController : AdminControllerBase
    {
        private readonly IAdminService _adminService;
        private readonly IAiService _aiService;
        private readonly DataSeeder _seeder;
        private readonly ILogger<SettingsController> _logger;

        public SettingsController(IAdminService adminService, IAiService aiService, DataSeeder seeder,
            ILogger<SettingsController> logger, IStringLocalizer<SharedResource> localizer) : base(localizer)
        {
            _adminService = adminService;
            _aiService = aiService;
            _seeder = seeder;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.AiConfigured = _aiService.IsConfigured;
            return View(new ChangePasswordDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            ViewBag.AiConfigured = _aiService.IsConfigured;
            if (!ModelState.IsValid) return View("Index", dto);

            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
            if (!await _adminService.ChangePasswordAsync(adminId, dto.CurrentPassword, dto.NewPassword))
            {
                ModelState.AddModelError(nameof(dto.CurrentPassword), L["Mevcut şifre hatalı."]);
                return View("Index", dto);
            }
            Notify(L["Şifreniz değiştirildi."]);
            return RedirectToAction("Index");
        }

        // Örnek veriyi (192 kayıt) yeniden yükler. Admin hesabı korunur.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetDemoData(string confirm)
        {
            if (confirm != "EVET" && confirm != "YES" && confirm != "JA")
            {
                Notify(L["Onay metni hatalı. İşlem yapılmadı."], "error");
                return RedirectToAction("Index");
            }
            try
            {
                await _seeder.ResetDemoDataAsync();
                Notify(L["Örnek veri yeniden yüklendi."]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Örnek veri yüklenemedi");
                Notify(L["Örnek veri yüklenemedi. MongoDB bağlantısını kontrol edin."], "error");
            }
            return RedirectToAction("Index");
        }
    }
}
