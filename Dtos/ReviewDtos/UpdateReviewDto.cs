using System.ComponentModel.DataAnnotations;
using MYAcademy_AirBnB.Enums;

namespace MYAcademy_AirBnB.Dtos.ReviewDtos
{
    public class UpdateReviewDto
    {
        public string ReviewId { get; set; } = string.Empty;
        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [Display(Name = "Konaklama")]
        public string HouseId { get; set; } = string.Empty;
        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [Display(Name = "Müşteri")]
        public string AppUserId { get; set; } = string.Empty;
        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [StringLength(1500, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Yorum")]
        public string Comment { get; set; } = string.Empty;
        [Range(1, 5, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
        [Display(Name = "Puan")]
        public int Rating { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; } = true;
        public ReviewStatus Status { get; set; } = ReviewStatus.Pending;
    }
}
