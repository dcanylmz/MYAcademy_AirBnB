using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirBnB.Dtos.HouseDtos
{
    public class UpdateHouseDto
    {
        public string HouseId { get; set; } = string.Empty;
        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [StringLength(80, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Başlık")]
        public string Title { get; set; } = string.Empty;
        [StringLength(3000, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }
        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [Display(Name = "Kategori")]
        public string CategoryId { get; set; } = string.Empty;
        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [Display(Name = "Bölge")]
        public string DistrictId { get; set; } = string.Empty;
        [StringLength(200, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Adres")]
        public string? Address { get; set; }
        [Range(1, 1000000, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
        [Display(Name = "Gecelik fiyat")]
        public decimal PricePerNight { get; set; }
        [Range(1, 30, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
        [Display(Name = "Misafir kapasitesi")]
        public int GuestCapacity { get; set; }
        [Range(0, 30, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
        [Display(Name = "Yatak odası")]
        public int BedroomCount { get; set; }
        [Range(0, 50, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
        [Display(Name = "Yatak")]
        public int BedCount { get; set; }
        [Range(0, 20, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
        [Display(Name = "Banyo")]
        public int BathroomCount { get; set; }
        [Range(0, 10000, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
        [Display(Name = "Alan (m²)")]
        public int SquareMeters { get; set; }
        [StringLength(500, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Kapak görseli")]
        public string? ImageUrl { get; set; }
        public List<string> Images { get; set; } = new();
        public List<string> AmenityIds { get; set; } = new();
        [Range(-90, 90, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
        [Display(Name = "Enlem")]
        public double Latitude { get; set; }
        [Range(-180, 180, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
        [Display(Name = "Boylam")]
        public double Longitude { get; set; }
        public Dictionary<string, string> TitleTranslations { get; set; } = new();
        public Dictionary<string, string> DescriptionTranslations { get; set; } = new();
        public bool IsActive { get; set; } = true;
        public bool IsFeatured { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
