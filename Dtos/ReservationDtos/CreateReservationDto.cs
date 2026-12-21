using System.ComponentModel.DataAnnotations;
using MYAcademy_AirBnB.Enums;

namespace MYAcademy_AirBnB.Dtos.ReservationDtos
{
    // Gecelik fiyat ve toplam tutar formdan ALINMAZ: servis rezervasyon anında evin fiyatından hesaplar.
    public class CreateReservationDto
    {
        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [Display(Name = "Konaklama")]
        public string HouseId { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [Display(Name = "Müşteri")]
        public string AppUserId { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Giriş tarihi")]
        public DateTime CheckInDate { get; set; } = DateTime.Today.AddDays(1);

        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Çıkış tarihi")]
        public DateTime CheckOutDate { get; set; } = DateTime.Today.AddDays(3);

        [Range(1, 30, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
        [Display(Name = "Kişi sayısı")]
        public int GuestCount { get; set; } = 2;

        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;
    }
}
