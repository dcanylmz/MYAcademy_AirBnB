using MYAcademy_AirBnB.Dtos.ReservationDtos;
using MYAcademy_AirBnB.Dtos.ReviewDtos;

namespace MYAcademy_AirBnB.Dtos.DashboardDtos
{
    // Dashboard'daki bütün değerler veritabanından dinamik hesaplanır; hiçbiri saklanmaz.
    public class DashboardDto
    {
        // Gelir
        public decimal TotalRevenue { get; set; }            // onaylı + tamamlanan
        public decimal ThisMonthRevenue { get; set; }
        public decimal LastMonthRevenue { get; set; }
        public decimal ExpectedRevenue { get; set; }         // gelecekteki onaylı/bekleyen rezervasyonlar

        // Doluluk (iptaller hariç)
        public double OccupancyLast30Days { get; set; }      // %
        public double OccupancyNext30Days { get; set; }      // %

        // Rezervasyon
        public long TotalReservations { get; set; }
        public long PendingReservations { get; set; }
        public long ActiveReservations { get; set; }         // şu an konaklayan
        public double CancellationRate { get; set; }         // %
        public double AverageStayNights { get; set; }
        public int UpcomingCheckIns7Days { get; set; }

        // Konaklama ve müşteri
        public long TotalHouses { get; set; }
        public long PublishedHouses { get; set; }
        public decimal AverageNightlyPrice { get; set; }
        public long TotalCustomers { get; set; }
        public int VipCustomers { get; set; }
        public long NewCustomersLast30Days { get; set; }

        // Yorum
        public ReviewStatisticsDto Reviews { get; set; } = new();

        // Grafikler
        public List<ChartPointDto> MonthlyRevenue { get; set; } = new();
        public List<ChartPointDto> StatusDistribution { get; set; } = new();
        public List<ChartPointDto> RevenueByDistrict { get; set; } = new();

        // Listeler
        public List<TopHouseDto> TopHouses { get; set; } = new();
        public List<ResultReservationDto> Upcoming { get; set; } = new();
    }

    public class ChartPointDto
    {
        public string Label { get; set; } = string.Empty;
        public decimal Value { get; set; }
        public string? Key { get; set; }
    }

    public class TopHouseDto
    {
        public string HouseId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string DistrictName { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public int ReservationCount { get; set; }
        public double AverageRating { get; set; }
    }
}
