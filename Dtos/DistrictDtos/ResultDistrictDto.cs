using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirBnB.Dtos.DistrictDtos
{
    public class ResultDistrictDto
    {
        public string DistrictId { get; set; } = string.Empty;
        public string DistrictName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public Dictionary<string, string> NameTranslations { get; set; } = new();
        public Dictionary<string, string> DescriptionTranslations { get; set; } = new();
        public bool IsShowcase { get; set; }
        public bool IsActive { get; set; } = true;

        // İstatistikler: veritabanında saklanmaz, Houses ve Reservations'tan hesaplanır
        public int HouseCount { get; set; }
        public decimal AveragePrice { get; set; }
        public decimal Revenue { get; set; }
        public int ReservationCount { get; set; }
    }
}
