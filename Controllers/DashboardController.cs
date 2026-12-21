using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirBnB.Controllers.Base;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Controllers
{
    public class DashboardController : AdminControllerBase
    {
        private readonly IDashboardService _dashboardService;
        private readonly IAiService _aiService;

        public DashboardController(IDashboardService dashboardService, IAiService aiService, IStringLocalizer<SharedResource> localizer)
            : base(localizer)
        {
            _dashboardService = dashboardService;
            _aiService = aiService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.AiConfigured = _aiService.IsConfigured;
            return View(await _dashboardService.GetDashboardAsync());
        }

        // AI senaryosu 4: yönetim raporu. AI'a SADECE toplu sayılar gönderilir (kişisel veri yok).
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AiReport()
        {
            var d = await _dashboardService.GetDashboardAsync();
            var snapshot = new
            {
                d.TotalRevenue, d.ThisMonthRevenue, d.LastMonthRevenue, d.ExpectedRevenue,
                OccupancyLast30DaysPercent = d.OccupancyLast30Days,
                OccupancyNext30DaysPercent = d.OccupancyNext30Days,
                d.TotalReservations, d.PendingReservations, CancellationRatePercent = d.CancellationRate,
                d.AverageStayNights, d.UpcomingCheckIns7Days,
                d.PublishedHouses, d.AverageNightlyPrice,
                d.TotalCustomers, d.VipCustomers, d.NewCustomersLast30Days,
                Reviews = new
                {
                    d.Reviews.AverageRating, PositivePercent = d.Reviews.PositiveRatio, d.Reviews.Last30DaysCount,
                    d.Reviews.Last30DaysAverage, d.Reviews.PendingCount, Distribution1to5 = d.Reviews.Distribution
                },
                MonthlyRevenue = d.MonthlyRevenue.Select(x => new { x.Label, x.Value }),
                RevenueByDistrict = d.RevenueByDistrict.Select(x => new { x.Label, x.Value }),
                TopHouses = d.TopHouses.Select(x => new { x.Title, x.DistrictName, x.Revenue, x.ReservationCount, x.AverageRating })
            };
            var json = JsonSerializer.Serialize(snapshot);
            var result = await _aiService.GenerateManagementReportAsync(json, LocalizationExtensions.CurrentLanguage);
            return Json(new { success = result.Success, text = result.Data, error = result.Error });
        }
    }
}
