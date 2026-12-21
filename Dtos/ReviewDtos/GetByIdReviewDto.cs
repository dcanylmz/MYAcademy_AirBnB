using System.ComponentModel.DataAnnotations;
using MYAcademy_AirBnB.Enums;

namespace MYAcademy_AirBnB.Dtos.ReviewDtos
{
    public class GetByIdReviewDto
    {
        public string ReviewId { get; set; } = string.Empty;
        public string HouseId { get; set; } = string.Empty;
        public string AppUserId { get; set; } = string.Empty;
        public string Comment { get; set; } = string.Empty;
        public int Rating { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; } = true;
        public ReviewStatus Status { get; set; } = ReviewStatus.Pending;
    }
}
