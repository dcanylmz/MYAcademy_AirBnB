using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirBnB.Dtos.AmenityDtos
{
    public class GetByIdAmenityDto
    {
        public string AmenityId { get; set; } = string.Empty;
        public string AmenityName { get; set; } = string.Empty;
        public string AmenityIcon { get; set; } = string.Empty;
        public Dictionary<string, string> NameTranslations { get; set; } = new();
        public bool IsActive { get; set; } = true;
    }
}
