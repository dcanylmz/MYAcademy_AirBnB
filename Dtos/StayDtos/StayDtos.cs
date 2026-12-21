using System.ComponentModel.DataAnnotations;
using MYAcademy_AirBnB.Dtos.AmenityDtos;
using MYAcademy_AirBnB.Dtos.CategoryDtos;
using MYAcademy_AirBnB.Dtos.DistrictDtos;
using MYAcademy_AirBnB.Dtos.HouseDtos;
using MYAcademy_AirBnB.Dtos.ReviewDtos;

namespace MYAcademy_AirBnB.Dtos.StayDtos
{
    // Ziyaretçi listeleme filtresi (query string'den bağlanır)
    public class StayFilterDto
    {
        public string? DistrictId { get; set; }
        public string? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? Guests { get; set; }
        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }
        public double? MinRating { get; set; }
        public List<string> AmenityIds { get; set; } = new();
        public string Sort { get; set; } = "recommended";   // recommended | price_asc | price_desc | rating | newest
        public int Page { get; set; } = 1;

        public bool HasDates => CheckIn.HasValue && CheckOut.HasValue && CheckOut.Value.Date > CheckIn.Value.Date;
        public int Nights => HasDates ? (CheckOut!.Value.Date - CheckIn!.Value.Date).Days : 0;
    }

    public class StaySearchResultDto
    {
        public StayFilterDto Filter { get; set; } = new();
        public List<ResultHouseDto> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageCount { get; set; }
        public List<ResultDistrictDto> Districts { get; set; } = new();
        public List<ResultCategoryDto> Categories { get; set; } = new();
        public List<ResultAmenityDto> Amenities { get; set; } = new();
        public decimal MaxPriceInCatalog { get; set; }
    }

    public class HomePageDto
    {
        public List<ResultDistrictDto> Districts { get; set; } = new();
        public List<ResultCategoryDto> Categories { get; set; } = new();
        public Dictionary<string, int> CategoryHouseCounts { get; set; } = new();
        public List<ResultHouseDto> FeaturedHouses { get; set; } = new();
        public List<ResultReviewWithAppUsersDto> Reviews { get; set; } = new();
        public long HouseCount { get; set; }
        public long DistrictCount { get; set; }
        public double AverageRating { get; set; }
        public long ReviewCount { get; set; }
    }

    public class StayDetailDto
    {
        public ResultHouseDto House { get; set; } = new();
        public ResultDistrictDto? District { get; set; }
        public ResultCategoryDto? Category { get; set; }
        public List<ResultAmenityDto> Amenities { get; set; } = new();
        public List<string> Gallery { get; set; } = new();
        public List<ResultReviewWithAppUsersDto> Reviews { get; set; } = new();
        public List<ResultHouseDto> Similar { get; set; } = new();
        public List<(DateTime CheckIn, DateTime CheckOut)> BookedRanges { get; set; } = new();
        public int[] RatingDistribution { get; set; } = new int[5];
    }

    // Üyeliksiz rezervasyon talebi (opsiyonel özellik)
    public class ReservationRequestDto
    {
        [Required]
        public string HouseId { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Ad")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Soyad")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [StringLength(30, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Telefon")]
        public string? PhoneNumber { get; set; }

        [StringLength(60, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Ülke")]
        public string? Country { get; set; }

        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [Display(Name = "Giriş tarihi")]
        public DateTime CheckIn { get; set; }

        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [Display(Name = "Çıkış tarihi")]
        public DateTime CheckOut { get; set; }

        [Range(1, 30, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
        [Display(Name = "Kişi sayısı")]
        public int Guests { get; set; } = 2;
    }
}
