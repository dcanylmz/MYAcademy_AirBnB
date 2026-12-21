using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using MYAcademy_AirBnB.Controllers.Base;
using MYAcademy_AirBnB.Dtos.ReviewDtos;
using MYAcademy_AirBnB.Enums;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Controllers
{
    public class ReviewController : AdminControllerBase
    {
        private readonly IReviewService _reviewService;
        private readonly IHouseService _houseService;
        private readonly IAppUserService _appUserService;
        private readonly IAiService _aiService;
        private readonly IMapper _mapper;

        public ReviewController(IReviewService reviewService, IHouseService houseService, IAppUserService appUserService,
            IAiService aiService, IMapper mapper, IStringLocalizer<SharedResource> localizer) : base(localizer)
        {
            _reviewService = reviewService;
            _houseService = houseService;
            _appUserService = appUserService;
            _aiService = aiService;
            _mapper = mapper;
        }

        // Konaklama ve müşteri seçimi dropdown ile yapılır: elle geçersiz ID girilemez
        private async Task LoadDropdownsAsync()
        {
            var houses = await _houseService.GetAllHousesAsync();
            ViewBag.Houses = houses.OrderBy(x => x.Title)
                .Select(x => new SelectListItem { Text = x.Title, Value = x.HouseId }).ToList();
            var users = await _appUserService.GetAllAppUsersAsync();
            ViewBag.Users = users.OrderBy(x => x.FirstName)
                .Select(x => new SelectListItem { Text = $"{x.FirstName} {x.LastName} ({x.Email})", Value = x.AppUserId }).ToList();
        }

        // Tek liste: müşteri ve konaklama ADLARI, durum, puan + istatistikler
        public async Task<IActionResult> ReviewList()
        {
            var values = await _reviewService.GetAllReviewsWithAppUsersAsync();
            ViewBag.Statistics = await _reviewService.GetStatisticsAsync();
            return View(values);
        }

        // Eski sade liste yeni listeye yönlendirilir
        public IActionResult ReviewList2() => RedirectToAction("ReviewList");

        [HttpGet]
        public async Task<IActionResult> CreateReview()
        {
            await LoadDropdownsAsync();
            return View(new CreateReviewDto { CreatedDate = DateTime.Now, Rating = 5, IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateReview(CreateReviewDto createReviewDto)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync();
                return View(createReviewDto);
            }
            await _reviewService.CreateReviewAsync(createReviewDto);
            Notify(L["Değerlendirme eklendi."]);
            return RedirectToAction("ReviewList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateReview(string id)
        {
            var value = await _reviewService.GetByIdReviewAsync(id);
            if (value == null) return RedirectToAction("ReviewList");
            await LoadDropdownsAsync();
            return View(value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateReview(UpdateReviewDto updateReviewDto)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync();
                return View(_mapper.Map<GetByIdReviewDto>(updateReviewDto));
            }
            await _reviewService.UpdateReviewAsync(updateReviewDto);
            Notify(L["Değerlendirme güncellendi."]);
            return RedirectToAction("ReviewList");
        }

        public async Task<IActionResult> DeleteReview(string id)
        {
            await _reviewService.DeleteReviewAsync(id);
            Notify(L["Değerlendirme silindi."]);
            return RedirectToAction("ReviewList");
        }

        // Hızlı moderasyon: onayla / reddet / gizle / göster
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Moderate(string id, string operation)
        {
            switch (operation)
            {
                case "approve": await _reviewService.SetStatusAsync(id, ReviewStatus.Approved); Notify(L["Yorum onaylandı ve yayına alındı."]); break;
                case "reject": await _reviewService.SetStatusAsync(id, ReviewStatus.Rejected); Notify(L["Yorum reddedildi."]); break;
                case "hide": await _reviewService.SetVisibilityAsync(id, false); Notify(L["Yorum gizlendi."]); break;
                case "show": await _reviewService.SetVisibilityAsync(id, true); Notify(L["Yorum tekrar görünür."]); break;
            }
            return RedirectToAction("ReviewList");
        }

        // AI senaryosu 2: yorum analizi (duygu, şikâyetler, öneriler)
        [HttpGet]
        public async Task<IActionResult> Analysis(string? houseId)
        {
            var houses = await _houseService.GetAllHousesAsync();
            ViewBag.Houses = houses.OrderBy(x => x.Title)
                .Select(x => new SelectListItem { Text = x.Title, Value = x.HouseId, Selected = x.HouseId == houseId }).ToList();
            ViewBag.HouseId = houseId;
            ViewBag.AiConfigured = _aiService.IsConfigured;
            ViewBag.Statistics = await _reviewService.GetStatisticsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Analyze(string? houseId)
        {
            var comments = await _reviewService.GetCommentsForAnalysisAsync(houseId);
            string? houseTitle = null;
            if (!string.IsNullOrWhiteSpace(houseId))
                houseTitle = (await _houseService.GetByIdHouseAsync(houseId))?.Title;

            var result = await _aiService.AnalyzeReviewsAsync(comments, houseTitle, LocalizationExtensions.CurrentLanguage);
            return Json(new { success = result.Success, data = result.Data, error = result.Error, count = comments.Count });
        }
    }
}
