using System.ComponentModel.DataAnnotations;
using MYAcademy_AirBnB.Enums;

namespace MYAcademy_AirBnB.Dtos.AppUserDtos
{
    public class ResultAppUserDto
    {
        public string AppUserId { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Country { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ProfileImageUrl { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; } = true;

        // İstatistikler: Reservations collection'ından hesaplanır (iptaller hariç)
        public int ReservationCount { get; set; }
        public decimal TotalSpent { get; set; }
        public DateTime? LastStayDate { get; set; }
        public CustomerSegment Segment { get; set; } = CustomerSegment.New;
    }
}
