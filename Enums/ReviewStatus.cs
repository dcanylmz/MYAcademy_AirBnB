using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirBnB.Enums
{
    public enum ReviewStatus
    {
        [Display(Name = "Beklemede")] Pending = 0,
        [Display(Name = "Onaylandı")] Approved = 1,
        [Display(Name = "Reddedildi")] Rejected = 2
    }
}