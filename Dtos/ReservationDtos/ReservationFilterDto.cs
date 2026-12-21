using MYAcademy_AirBnB.Enums;

namespace MYAcademy_AirBnB.Dtos.ReservationDtos
{
    public class ReservationFilterDto
    {
        public string? Search { get; set; }
        public ReservationStatus? Status { get; set; }
        public PaymentStatus? PaymentStatus { get; set; }
        public string? HouseId { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
    }
}
