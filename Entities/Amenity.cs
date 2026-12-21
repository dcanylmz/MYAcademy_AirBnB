using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MYAcademy_AirBnB.Entities
{
    [BsonIgnoreExtraElements]
    public class Amenity
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string AmenityId { get; set; }
        public string AmenityName { get; set; }
        public string AmenityIcon { get; set; }

        // Çoklu dil: Türkçe asıl alanda, diğer diller burada ("en", "de")
        public Dictionary<string, string> NameTranslations { get; set; } = new();
        public bool IsActive { get; set; } = true;

    }
}
