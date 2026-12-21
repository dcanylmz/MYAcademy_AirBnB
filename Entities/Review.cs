using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MYAcademy_AirBnB.Enums;

namespace MYAcademy_AirBnB.Entities
{
    [BsonIgnoreExtraElements]
    public class Review
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ReviewId { get; set; }
        public string HouseId { get; set; }
        public string AppUserId { get; set; }
        public string Comment { get; set; }
        public int Rating { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;

        [BsonRepresentation(BsonType.String)]
        public ReviewStatus Status { get; set; } = ReviewStatus.Pending;

    }
}
