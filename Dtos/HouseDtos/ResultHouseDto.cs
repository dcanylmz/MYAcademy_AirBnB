using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirBnB.Dtos.HouseDtos
{
    public class ResultHouseDto
    {
        public string HouseId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string CategoryId { get; set; } = string.Empty;
        public string? CategoryName { get; set; }
        public string DistrictId { get; set; } = string.Empty;
        public string? DistrictName { get; set; }
        public string? Address { get; set; }
        public decimal PricePerNight { get; set; }
        public int GuestCapacity { get; set; }
        public int BedroomCount { get; set; }
        public int BedCount { get; set; }
        public int BathroomCount { get; set; }
        public int SquareMeters { get; set; }
        public string? ImageUrl { get; set; }
        public List<string> Images { get; set; } = new();
        public List<string> AmenityIds { get; set; } = new();
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public Dictionary<string, string> TitleTranslations { get; set; } = new();
        public Dictionary<string, string> DescriptionTranslations { get; set; } = new();
        public bool IsActive { get; set; } = true;
        public bool IsFeatured { get; set; }
        public DateTime CreatedDate { get; set; }

        // Hesaplanan alanlar (saklanmaz)
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public int ReservationCount { get; set; }
        public List<string> AmenityNames { get; set; } = new();
    }
}
