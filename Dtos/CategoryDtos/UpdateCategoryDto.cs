using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirBnB.Dtos.CategoryDtos
{
    public class UpdateCategoryDto
    {
        public string CategoryId { get; set; } = string.Empty;
        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Kategori adı")]
        public string CategoryName { get; set; } = string.Empty;
        [StringLength(250, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }
        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [Display(Name = "İkon")]
        public string Icon { get; set; } = string.Empty;
        public Dictionary<string, string> NameTranslations { get; set; } = new();
        public Dictionary<string, string> DescriptionTranslations { get; set; } = new();
        public bool IsActive { get; set; } = true;
    }
}
