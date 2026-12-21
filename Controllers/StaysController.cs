using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirBnB.Dtos.StayDtos;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Controllers
{
    // Ziyaretçi arayüzü: konaklama listeleme, filtreleme, detay ve rezervasyon talebi
    [AllowAnonymous]
    public class StaysController : Controller
    {
        private readonly IStayService _stayService;
        private readonly IReservationService _reservationService;
        private readonly IStringLocalizer<SharedResource> _l;

        public StaysController(IStayService stayService, IReservationService reservationService, IStringLocalizer<SharedResource> localizer)
        {
            _stayService = stayService;
            _reservationService = reservationService;
            _l = localizer;
        }

        public async Task<IActionResult> Index(StayFilterDto filter)
        {
            return View(await _stayService.SearchAsync(filter ?? new StayFilterDto()));
        }

        public async Task<IActionResult> Detail(string id)
        {
            var detail = await _stayService.GetDetailAsync(id);
            if (detail == null) return NotFound();
            return View(detail);
        }

        // Tarih bazlı ücret hesabı (detay sayfasındaki form çağırır)
        [HttpGet]
        public async Task<IActionResult> Quote(string houseId, DateTime checkIn, DateTime checkOut, int guests = 1)
        {
            var quote = await _reservationService.GetQuoteAsync(houseId, checkIn, checkOut, guests);
            return Json(new
            {
                quote.IsValid,
                quote.IsAvailable,
                quote.Nights,
                pricePerNight = quote.PricePerNight.ToTry(),
                total = quote.TotalPrice.ToTry(),
                errors = quote.Errors
            });
        }

        // Üyeliksiz rezervasyon talebi → admin panelinde "Beklemede" olarak görünür
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendRequest(ReservationRequestDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["RequestErrors"] = string.Join("|", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return RedirectToAction("Detail", new { id = dto.HouseId });
            }

            var result = await _stayService.CreateRequestAsync(dto);
            if (!result.Succeeded)
            {
                TempData["RequestErrors"] = string.Join("|", result.Errors);
                return RedirectToAction("Detail", new { id = dto.HouseId });
            }

            TempData["RequestSuccess"] = _l["Rezervasyon talebiniz alındı. Onaylandığında size e-posta ile bilgi verilecek."].Value;
            return RedirectToAction("Detail", new { id = dto.HouseId });
        }
    }
}
