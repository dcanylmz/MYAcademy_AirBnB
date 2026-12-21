using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using MYAcademy_AirBnB.Controllers.Base;
using MYAcademy_AirBnB.Dtos.ReservationDtos;
using MYAcademy_AirBnB.Enums;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Controllers
{
    public class ReservationController : AdminControllerBase
    {
        private readonly IReservationService _reservationService;
        private readonly IHouseService _houseService;
        private readonly IAppUserService _appUserService;
        private readonly IReportService _reportService;

        public ReservationController(IReservationService reservationService, IHouseService houseService,
            IAppUserService appUserService, IReportService reportService, IStringLocalizer<SharedResource> localizer) : base(localizer)
        {
            _reservationService = reservationService;
            _houseService = houseService;
            _appUserService = appUserService;
            _reportService = reportService;
        }

        private async Task LoadDropdownsAsync()
        {
            var houses = await _houseService.GetAllHousesWithDetailsAsync();
            ViewBag.Houses = houses.OrderBy(x => x.Title)
                .Select(x => new SelectListItem
                {
                    Text = $"{x.Title} — {x.DistrictName} ({x.PricePerNight.ToTry()} / {L["gece"]}, {x.GuestCapacity} {L["kişi"]})",
                    Value = x.HouseId
                }).ToList();
            // Ücret önizlemesi için evlerin fiyat ve kapasitesi
            ViewBag.HouseInfo = houses.ToDictionary(x => x.HouseId, x => new { price = x.PricePerNight, capacity = x.GuestCapacity });

            var users = await _appUserService.GetAllAppUsersAsync();
            ViewBag.Users = users.Where(x => x.IsActive).OrderBy(x => x.FirstName)
                .Select(x => new SelectListItem { Text = $"{x.FirstName} {x.LastName} — {x.Email}", Value = x.AppUserId })
                .ToList();
        }

        // Liste + filtreler. İlişkili sorgu: Reservation → House (+District) + AppUser
        public async Task<IActionResult> ReservationList(ReservationFilterDto filter)
        {
            var values = await _reservationService.GetAllWithDetailsAsync(filter);
            ViewBag.Filter = filter;
            var houses = await _houseService.GetAllHousesAsync();
            ViewBag.Houses = houses.OrderBy(x => x.Title).Select(x => new SelectListItem { Text = x.Title, Value = x.HouseId, Selected = x.HouseId == filter.HouseId }).ToList();
            return View(values);
        }

        public async Task<IActionResult> ReservationDetail(string id)
        {
            var value = await _reservationService.GetDetailAsync(id);
            if (value == null) return RedirectToAction("ReservationList");
            return View(value);
        }

        [HttpGet]
        public async Task<IActionResult> CreateReservation(string? houseId, string? appUserId)
        {
            await LoadDropdownsAsync();
            return View(new CreateReservationDto { HouseId = houseId ?? "", AppUserId = appUserId ?? "" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateReservation(CreateReservationDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _reservationService.CreateAsync(dto);
                if (result.Succeeded)
                {
                    Notify(L["Rezervasyon oluşturuldu."]);
                    return RedirectToAction("ReservationDetail", new { id = result.Id });
                }
                AddErrors(result.Errors);
            }
            await LoadDropdownsAsync();
            return View(dto);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateReservation(string id)
        {
            var value = await _reservationService.GetByIdAsync(id);
            if (value == null) return RedirectToAction("ReservationList");
            await LoadDropdownsAsync();
            ViewBag.Original = value;
            return View(new UpdateReservationDto
            {
                ReservationId = value.ReservationId,
                HouseId = value.HouseId,
                AppUserId = value.AppUserId,
                CheckInDate = value.CheckInDate,
                CheckOutDate = value.CheckOutDate,
                GuestCount = value.GuestCount,
                Status = value.Status,
                PaymentStatus = value.PaymentStatus
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateReservation(UpdateReservationDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _reservationService.UpdateAsync(dto);
                if (result.Succeeded)
                {
                    Notify(L["Rezervasyon güncellendi."]);
                    return RedirectToAction("ReservationDetail", new { id = dto.ReservationId });
                }
                AddErrors(result.Errors);
            }
            await LoadDropdownsAsync();
            ViewBag.Original = await _reservationService.GetByIdAsync(dto.ReservationId);
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(string id, ReservationStatus status, string? returnUrl)
        {
            var result = await _reservationService.ChangeStatusAsync(id, status);
            if (result.Succeeded) Notify(L["Rezervasyon durumu güncellendi."]);
            else Notify(string.Join(" ", result.Errors), "error");
            return LocalRedirectOr(returnUrl, id);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePayment(string id, PaymentStatus paymentStatus, string? returnUrl)
        {
            await _reservationService.ChangePaymentStatusAsync(id, paymentStatus);
            Notify(L["Ödeme durumu güncellendi."]);
            return LocalRedirectOr(returnUrl, id);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteReservation(string id)
        {
            await _reservationService.DeleteAsync(id);
            Notify(L["Rezervasyon silindi."]);
            return RedirectToAction("ReservationList");
        }

        // Tarih bazlı ücret önizlemesi (formdaki JavaScript çağırır)
        [HttpGet]
        public async Task<IActionResult> Quote(string houseId, DateTime checkIn, DateTime checkOut, int guests, string? excludeId)
        {
            var quote = await _reservationService.GetQuoteAsync(houseId, checkIn, checkOut, guests,
                string.IsNullOrEmpty(excludeId) ? null : excludeId);
            return Json(quote);
        }

        // Takvim: giriş/çıkışlar, durumlar ve yaklaşan 7 gün
        public async Task<IActionResult> Calendar(int? year, int? month)
        {
            var today = DateTime.Today;
            var first = new DateTime(year ?? today.Year, Math.Clamp(month ?? today.Month, 1, 12), 1);
            // Takvim ızgarası pazartesiden başlar
            var offset = ((int)first.DayOfWeek + 6) % 7;
            var gridStart = first.AddDays(-offset);
            var gridEnd = gridStart.AddDays(41);

            ViewBag.Month = first;
            ViewBag.GridStart = gridStart;
            ViewBag.Reservations = await _reservationService.GetInRangeAsync(gridStart, gridEnd);
            ViewBag.Upcoming = await _reservationService.GetUpcomingAsync(7);
            return View();
        }

        // Bonus: Excel raporu (listedeki filtrelerle aynı)
        public async Task<IActionResult> Export(ReservationFilterDto filter)
        {
            var values = await _reservationService.GetAllWithDetailsAsync(filter);
            var bytes = _reportService.CreateReservationExcel(values, $"Stayora — {L["Rezervasyon Raporu"]} ({DateTime.Now:dd.MM.yyyy HH:mm})");
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"stayora-rezervasyonlar-{DateTime.Now:yyyyMMdd-HHmm}.xlsx");
        }

        private IActionResult LocalRedirectOr(string? returnUrl, string id)
            => !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? LocalRedirect(returnUrl)
                : RedirectToAction("ReservationDetail", new { id });
    }
}
