using MYAcademy_AirBnB.Enums;

namespace MYAcademy_AirBnB.Dtos.ReviewDtos
{
    public class ResultReviewWithAppUsersDto
    {
        public string ReviewId { get; set; }
        public string HouseId { get; set; }
        public string AppUserId { get; set; }
        public string HouseTitle { get; set; }
        public string Comment { get; set; }
        public int Rating { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
        public ReviewStatus Status { get; set; } = ReviewStatus.Pending;
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? HouseImageUrl { get; set; }
        public string? CustomerCountry { get; set; }

        public string CustomerName => $"{FirstName} {LastName}".Trim();
    }
}
