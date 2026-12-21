using MYAcademy_AirBnB.Enums;

namespace MYAcademy_AirBnB.Dtos.ReservationDtos
{
    public class GetByIdReservationDto
    {
        public string ReservationId { get; set; } = string.Empty;
        public string HouseId { get; set; } = string.Empty;
        public string AppUserId { get; set; } = string.Empty;
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int GuestCount { get; set; }
        public decimal PricePerNight { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime CreatedDate { get; set; }
        public ReservationStatus Status { get; set; }
        public PaymentStatus PaymentStatus { get; set; }

        public int NightCount => Math.Max(0, (CheckOutDate.Date - CheckInDate.Date).Days);
    }
}
