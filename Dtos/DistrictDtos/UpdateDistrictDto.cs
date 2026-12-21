using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirBnB.Dtos.DistrictDtos
{
    public class UpdateDistrictDto
    {
        public string DistrictId { get; set; } = string.Empty;
        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [StringLength(60, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Bölge adı")]
        public string DistrictName { get; set; } = string.Empty;
        [StringLength(1000, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }
        [StringLength(500, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Görsel")]
        public string? ImageUrl { get; set; }
        [Range(-90, 90, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
        [Display(Name = "Enlem")]
        public double Latitude { get; set; }
        [Range(-180, 180, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
        [Display(Name = "Boylam")]
        public double Longitude { get; set; }
        public Dictionary<string, string> NameTranslations { get; set; } = new();
        public Dictionary<string, string> DescriptionTranslations { get; set; } = new();
        public bool IsShowcase { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
