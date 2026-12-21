using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirBnB.Dtos.CategoryDtos
{
    public class GetByIdCategoryDto
    {
        public string CategoryId { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Icon { get; set; } = string.Empty;
        public Dictionary<string, string> NameTranslations { get; set; } = new();
        public Dictionary<string, string> DescriptionTranslations { get; set; } = new();
        public bool IsActive { get; set; } = true;
    }
}
