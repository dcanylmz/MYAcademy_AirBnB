using System.Globalization;
using MongoDB.Driver;
using MYAcademy_AirBnB.Data;
using MYAcademy_AirBnB.Dtos.DashboardDtos;
using MYAcademy_AirBnB.Entities;
using MYAcademy_AirBnB.Enums;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Services.Concrete
{
    // Dashboard istatistikleri MongoDB Aggregation ($match, $group, $sum, $avg) ile hesaplanır.
    public class DashboardService : IDashboardService
    {
        private readonly MongoContext _context;
        private readonly IReviewService _reviewService;
        private readonly IAppUserService _appUserService;
        private readonly IReservationService _reservationService;

        public DashboardService(MongoContext context, IReviewService reviewService,
            IAppUserService appUserService, IReservationService reservationService)
        {
            _context = context;
            _reviewService = reviewService;
            _appUserService = appUserService;
            _reservationService = reservationService;
        }

        // Gelir sayılan rezervasyonlar: onaylı ve tamamlanmış
        private static readonly ReservationStatus[] RevenueStatuses = { ReservationStatus.Confirmed, ReservationStatus.Completed };

        public async Task<DashboardDto> GetDashboardAsync()
        {
            var dto = new DashboardDto();
            var today = ReservationService.ToDay(DateTime.Now);
            var monthStart = new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var reservations = _context.Reservations;

            // ---------------- Gelir ----------------
            dto.TotalRevenue = await SumRevenueAsync(r => RevenueStatuses.Contains(r.Status));
            dto.ThisMonthRevenue = await SumRevenueAsync(r => RevenueStatuses.Contains(r.Status) && r.CheckInDate >= monthStart && r.CheckInDate < monthStart.AddMonths(1));
            dto.LastMonthRevenue = await SumRevenueAsync(r => RevenueStatuses.Contains(r.Status) && r.CheckInDate >= monthStart.AddMonths(-1) && r.CheckInDate < monthStart);
            dto.ExpectedRevenue = await SumRevenueAsync(r => (r.Status == ReservationStatus.Confirmed || r.Status == ReservationStatus.Pending) && r.CheckInDate >= today);

            // ---------------- Konaklamalar ----------------
            dto.TotalHouses = await _context.Houses.CountDocumentsAsync(x => true);
            dto.PublishedHouses = await _context.Houses.CountDocumentsAsync(x => x.IsActive);
            var priceAvg = await _context.Houses.Aggregate()
                .Match(x => x.IsActive)
                .Group(x => 1, g => new { Avg = g.Average(h => h.PricePerNight) })
                .FirstOrDefaultAsync();
            dto.AverageNightlyPrice = priceAvg == null ? 0 : Math.Round(priceAvg.Avg, 0);

            // ---------------- Doluluk ----------------
            var houseCount = Math.Max(1, dto.PublishedHouses);
            dto.OccupancyLast30Days = await OccupancyAsync(today.AddDays(-30), today, houseCount);
            dto.OccupancyNext30Days = await OccupancyAsync(today, today.AddDays(30), houseCount);

            // ---------------- Rezervasyonlar ----------------
            dto.TotalReservations = await reservations.CountDocumentsAsync(x => true);
            dto.PendingReservations = await reservations.CountDocumentsAsync(x => x.Status == ReservationStatus.Pending);
            dto.ActiveReservations = await reservations.CountDocumentsAsync(x => x.Status != ReservationStatus.Canceled && x.CheckInDate <= today && x.CheckOutDate > today);
            var canceled = await reservations.CountDocumentsAsync(x => x.Status == ReservationStatus.Canceled);
            dto.CancellationRate = dto.TotalReservations == 0 ? 0 : Math.Round(canceled * 100.0 / dto.TotalReservations, 1);

            var nonCanceled = await reservations.Find(x => x.Status != ReservationStatus.Canceled)
                .Project(x => new { x.CheckInDate, x.CheckOutDate })
                .ToListAsync();
            dto.AverageStayNights = nonCanceled.Count == 0 ? 0 : Math.Round(nonCanceled.Average(x => (x.CheckOutDate - x.CheckInDate).TotalDays), 1);

            var upcoming = await _reservationService.GetUpcomingAsync(7);
            dto.Upcoming = upcoming;
            dto.UpcomingCheckIns7Days = upcoming.Count(x => x.CheckInDate >= today);

            // ---------------- Müşteriler ----------------
            var customers = await _appUserService.GetAllAppUsersWithStatsAsync();
            dto.TotalCustomers = customers.Count;
            dto.VipCustomers = customers.Count(x => x.Segment == CustomerSegment.Vip);
            var last30 = DateTime.UtcNow.AddDays(-30);
            dto.NewCustomersLast30Days = customers.Count(x => x.CreatedDate >= last30);

            // ---------------- Yorumlar ----------------
            dto.Reviews = await _reviewService.GetStatisticsAsync();

            // ---------------- Grafik 1: Son 12 ayın geliri ($group by yıl+ay) ----------------
            var from12 = monthStart.AddMonths(-11);
            var monthly = await reservations.Aggregate()
                .Match(r => RevenueStatuses.Contains(r.Status) && r.CheckInDate >= from12)
                .Group(r => new { r.CheckInDate.Year, r.CheckInDate.Month }, g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Total = g.Sum(x => x.TotalPrice)
                })
                .ToListAsync();
            var culture = CultureInfo.CurrentUICulture;
            for (int i = 0; i < 12; i++)
            {
                var m = from12.AddMonths(i);
                var found = monthly.FirstOrDefault(x => x.Year == m.Year && x.Month == m.Month);
                dto.MonthlyRevenue.Add(new ChartPointDto
                {
                    Label = m.ToString("MMM yy", culture),
                    Value = found?.Total ?? 0
                });
            }

            // ---------------- Grafik 2: Rezervasyon durum dağılımı ----------------
            var statusGroups = await reservations.Aggregate()
                .Group(r => r.Status, g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();
            foreach (ReservationStatus s in Enum.GetValues<ReservationStatus>())
            {
                dto.StatusDistribution.Add(new ChartPointDto
                {
                    Key = s.ToString(),
                    Value = statusGroups.FirstOrDefault(x => x.Status == s)?.Count ?? 0
                });
            }

            // ---------------- Grafik 3: Bölgelere göre gelir + en çok kazandıran evler ----------------
            var revenueByHouse = await reservations.Aggregate()
                .Match(r => RevenueStatuses.Contains(r.Status))
                .Group(r => r.HouseId, g => new { HouseId = g.Key, Total = g.Sum(x => x.TotalPrice), Count = g.Count() })
                .ToListAsync();

            var houses = await _context.Houses.Find(x => true)
                .Project(h => new { h.HouseId, h.Title, h.TitleTranslations, h.DistrictId })
                .ToListAsync();
            var districts = await _context.Districts.Find(x => true).ToListAsync();
            var houseDict = houses.ToDictionary(x => x.HouseId);
            var districtNames = districts.ToDictionary(x => x.DistrictId, x => x.NameTranslations.Localize(x.DistrictName));
            var ratings = await _reviewService.GetRatingsByHouseAsync();

            var byDistrict = new Dictionary<string, decimal>();
            foreach (var r in revenueByHouse)
            {
                if (r.HouseId == null || !houseDict.TryGetValue(r.HouseId, out var h)) continue;
                var name = districtNames.GetValueOrDefault(h.DistrictId ?? "", "—");
                byDistrict[name] = byDistrict.GetValueOrDefault(name) + r.Total;
            }
            dto.RevenueByDistrict = byDistrict.OrderByDescending(x => x.Value)
                .Select(x => new ChartPointDto { Label = x.Key, Value = x.Value })
                .ToList();

            dto.TopHouses = revenueByHouse
                .Where(r => r.HouseId != null && houseDict.ContainsKey(r.HouseId))
                .OrderByDescending(r => r.Total)
                .Take(5)
                .Select(r =>
                {
                    var h = houseDict[r.HouseId];
                    return new TopHouseDto
                    {
                        HouseId = h.HouseId,
                        Title = h.TitleTranslations.Localize(h.Title),
                        DistrictName = districtNames.GetValueOrDefault(h.DistrictId ?? "", "—"),
                        Revenue = r.Total,
                        ReservationCount = r.Count,
                        AverageRating = ratings.TryGetValue(h.HouseId, out var rt) ? rt.Average : 0
                    };
                })
                .ToList();

            return dto;
        }

        private async Task<decimal> SumRevenueAsync(System.Linq.Expressions.Expression<Func<Reservation, bool>> filter)
        {
            var result = await _context.Reservations.Aggregate()
                .Match(filter)
                .Group(x => 1, g => new { Total = g.Sum(r => r.TotalPrice) })
                .FirstOrDefaultAsync();
            return result?.Total ?? 0;
        }

        // Doluluk = dolu gece sayısı / (yayındaki ev sayısı × gün sayısı). İptaller hariç tutulur.
        private async Task<double> OccupancyAsync(DateTime from, DateTime to, long houseCount)
        {
            var days = (to - from).Days;
            if (days <= 0) return 0;
            var overlapping = await _context.Reservations
                .Find(x => x.Status != ReservationStatus.Canceled && x.CheckInDate < to && x.CheckOutDate > from)
                .Project(x => new { x.CheckInDate, x.CheckOutDate })
                .ToListAsync();

            var bookedNights = overlapping.Sum(x =>
            {
                var start = x.CheckInDate > from ? x.CheckInDate : from;
                var end = x.CheckOutDate < to ? x.CheckOutDate : to;
                return Math.Max(0, (end - start).Days);
            });
            return Math.Round(Math.Min(100, bookedNights * 100.0 / (houseCount * days)), 1);
        }
    }
}
