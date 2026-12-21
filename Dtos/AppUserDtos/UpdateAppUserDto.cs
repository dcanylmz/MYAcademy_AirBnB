using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirBnB.Dtos.AppUserDtos
{
    public class UpdateAppUserDto
    {
        public string AppUserId { get; set; } = string.Empty;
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
        [StringLength(120, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;
        [StringLength(60, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Ülke")]
        public string? Country { get; set; }
        [StringLength(30, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Telefon")]
        public string? PhoneNumber { get; set; }
        [StringLength(500, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Profil görseli")]
        public string? ProfileImageUrl { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
