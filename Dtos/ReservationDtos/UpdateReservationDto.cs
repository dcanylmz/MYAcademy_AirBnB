using System.ComponentModel.DataAnnotations;
using MYAcademy_AirBnB.Enums;

namespace MYAcademy_AirBnB.Dtos.ReservationDtos
{
    public class UpdateReservationDto
    {
        [Required]
        public string ReservationId { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [Display(Name = "Konaklama")]
        public string HouseId { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [Display(Name = "Müşteri")]
        public string AppUserId { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Giriş tarihi")]
        public DateTime CheckInDate { get; set; }

        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Çıkış tarihi")]
        public DateTime CheckOutDate { get; set; }

        [Range(1, 30, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
        [Display(Name = "Kişi sayısı")]
        public int GuestCount { get; set; }

        public ReservationStatus Status { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
    }
}
