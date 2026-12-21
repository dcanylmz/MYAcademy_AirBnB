using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MYAcademy_AirBnB.Entities
{
    [BsonIgnoreExtraElements]
    public class House
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string HouseId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string CategoryId { get; set; }
        public string Address { get; set; }
        public string DistrictId { get; set; }
        [BsonRepresentation(BsonType.Decimal128)] // Sayısal saklanır: $sum, $avg ve fiyat filtreleri doğru çalışsın
        public decimal PricePerNight { get; set; }
        public int GuestCapacity { get; set; }
        public int BedroomCount { get; set; }
        public int BedCount { get; set; }
        public int BathroomCount { get; set; }
        public int SquareMeters { get; set; }
        public string ImageUrl { get; set; }

        public List<string> Images { get; set; } = new();
        public List<string> AmenityIds { get; set; } = new();

        // Harita (bonus): konaklamanın konumu
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        // Çoklu dil: Türkçe asıl alanlarda, diğer diller burada ("en", "de")
        public Dictionary<string, string> TitleTranslations { get; set; } = new();
        public Dictionary<string, string> DescriptionTranslations { get; set; } = new();
        public bool IsActive { get; set; } = true;
        public bool IsFeatured { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    }
}
