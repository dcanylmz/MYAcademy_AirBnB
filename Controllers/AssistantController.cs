using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirBnB.Dtos.AiDtos;
using MYAcademy_AirBnB.Dtos.StayDtos;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Controllers
{
    // AI senaryosu 1: Konaklama asistanı
    // 1) Ziyaretçinin doğal dildeki isteği AI ile arama kriterlerine çevrilir
    // 2) Kriterlerle MongoDB'de GERÇEK kayıtlar aranır
    // 3) Bulunan kayıtlar AI'a verilip kısa bir öneri metni yazdırılır
    [AllowAnonymous]
    public class AssistantController : Controller
    {
        private readonly IAiService _aiService;
        private readonly IStayService _stayService;
        private readonly IStringLocalizer<SharedResource> _l;

        public AssistantController(IAiService aiService, IStayService stayService, IStringLocalizer<SharedResource> localizer)
        {
            _aiService = aiService;
            _stayService = stayService;
            _l = localizer;
        }

        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.AiConfigured = _aiService.IsConfigured;
            return View(new AssistantResponseDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(string query)
        {
            ViewBag.AiConfigured = _aiService.IsConfigured;
            var response = new AssistantResponseDto { Query = (query ?? "").Trim() };
            if (string.IsNullOrWhiteSpace(response.Query))
            {
                response.Error = _l["Lütfen ne aradığınızı yazın."];
                return View(response);
            }
            if (response.Query.Length > 600) response.Query = response.Query[..600];

            var lang = LocalizationExtensions.CurrentLanguage;
            var catalog = await _stayService.SearchAsync(new StayFilterDto());
            var districts = catalog.Districts;
            var categories = catalog.Categories;
            var amenities = catalog.Amenities;

            var parsed = await _aiService.ParseStayRequestAsync(response.Query,
                districts.Select(d => d.DistrictName), categories.Select(c => c.CategoryName), amenities.Select(a => a.AmenityName), lang);
            if (!parsed.Success)
            {
                response.Error = parsed.Error;
                return View(response);
            }

            var c = parsed.Data!;
            response.Criteria = c;
            var filter = new StayFilterDto
            {
                MaxPrice = c.MaxBudgetPerNight,
                Guests = c.Guests,
                CheckIn = c.CheckIn,
                CheckOut = c.CheckOut,
                DistrictId = districts.FirstOrDefault(d => Same(d.DistrictName, c.District))?.DistrictId,
                CategoryId = categories.FirstOrDefault(x => Same(x.CategoryName, c.Category))?.CategoryId,
                AmenityIds = amenities.Where(a => c.Amenities.Any(n => Same(a.AmenityName, n))).Select(a => a.AmenityId).ToList(),
                Sort = "rating"
            };

            var found = await _stayService.SearchAsync(filter);
            // Hiç sonuç yoksa olanak filtresini gevşet (en çok sonuç kaybettiren filtre)
            if (found.TotalCount == 0 && filter.AmenityIds.Count > 0)
            {
                filter.AmenityIds = new();
                found = await _stayService.SearchAsync(filter);
            }
            response.Houses = found.Items.Take(4).ToList();

            // AI'a sadece konaklama bilgileri gider (kişisel veri yok)
            var summaries = response.Houses.Select(h =>
                $"{h.Title} | {h.DistrictName} | {h.CategoryName} | {h.PricePerNight.ToString("N0", CultureInfo.InvariantCulture)} TRY/night | " +
                $"up to {h.GuestCapacity} guests | rating {h.AverageRating:0.0} ({h.ReviewCount}) | amenities: {string.Join(", ", h.AmenityNames)}");
            var explanation = await _aiService.ExplainRecommendationsAsync(response.Query, summaries, lang);
            response.Answer = explanation.Success ? explanation.Data : null;
            if (!explanation.Success && response.Houses.Count == 0) response.Error = explanation.Error;

            ViewBag.Filter = filter;
            return View(response);
        }

        private static bool Same(string? a, string? b)
            => !string.IsNullOrWhiteSpace(a) && !string.IsNullOrWhiteSpace(b)
               && string.Equals(a.Trim(), b.Trim(), StringComparison.CurrentCultureIgnoreCase);
    }
}
