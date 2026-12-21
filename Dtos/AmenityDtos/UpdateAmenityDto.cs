using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirBnB.Dtos.AmenityDtos
{
    public class UpdateAmenityDto
    {
        public string AmenityId { get; set; } = string.Empty;
        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [StringLength(40, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Olanak adı")]
        public string AmenityName { get; set; } = string.Empty;
        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [Display(Name = "İkon")]
        public string AmenityIcon { get; set; } = string.Empty;
        public Dictionary<string, string> NameTranslations { get; set; } = new();
        public bool IsActive { get; set; } = true;
    }
}
