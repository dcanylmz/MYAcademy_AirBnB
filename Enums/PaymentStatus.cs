using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirBnB.Enums
{
    public enum PaymentStatus
    {
        [Display(Name = "Ödenmedi")] Unpaid = 0,
        [Display(Name = "Ödendi")] Paid = 1,
        [Display(Name = "İade Edildi")] Refunded = 2
    }
}