using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirBnB.Controllers.Base;
using MYAcademy_AirBnB.Dtos.AiDtos;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Controllers
{
    // Admin formlarındaki AI butonlarının çağırdığı uç noktalar (JSON döner).
    // AI hata verirse sadece mesaj döner; form ve kayıt işlemleri etkilenmez.
    public class AiController : AdminControllerBase
    {
        private readonly IAiService _aiService;

        public AiController(IAiService aiService, IStringLocalizer<SharedResource> localizer) : base(localizer)
        {
            _aiService = aiService;
        }

        // AI senaryosu 3: konaklama açıklaması üretimi. Metin forma yazılır; admin okuyup düzenler ve
        // "Kaydet"e basarak onaylar. Kaydetmeden hiçbir şey veritabanına yazılmaz.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HouseDescription([FromBody] HouseDescriptionRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request?.Title))
                return Json(new { success = false, error = L["Önce bir başlık girin."].Value });

            var result = await _aiService.GenerateHouseDescriptionAsync(request, "tr");
            return Json(new { success = result.Success, text = result.Data, error = result.Error });
        }

        // Bonus: Türkçe içeriği İngilizce ve Almancaya çevirir
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Translate([FromBody] TranslateRequestDto request)
        {
            var result = await _aiService.TranslateAsync(request?.Fields ?? new(), new[] { "en", "de" });
            return Json(new { success = result.Success, data = result.Data, error = result.Error });
        }
    }
}
