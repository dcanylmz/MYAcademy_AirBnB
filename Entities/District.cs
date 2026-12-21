using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MYAcademy_AirBnB.Entities
{
    [BsonIgnoreExtraElements]
    public class District
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string DistrictId { get; set; }
        public string DistrictName { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }

        // Harita ve popüler bölgeler için merkez koordinatı
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        // Çoklu dil: Türkçe asıl alanlarda, diğer diller burada ("en", "de")
        public Dictionary<string, string> NameTranslations { get; set; } = new();
        public Dictionary<string, string> DescriptionTranslations { get; set; } = new();
        public bool IsShowcase { get; set; }          // vitrin: ana sayfada gösterilsin mi?
        public bool IsActive { get; set; } = true;
    }
}
