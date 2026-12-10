using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirBnB.Enums
{
    public enum ReservationStatus
    {
        [Display(Name = "Beklemede")] Pending = 0,
        [Display(Name = "Onaylandı")] Approved = 1,
        [Display(Name = "İptal Edildi")] Canceled = 3
    }
}