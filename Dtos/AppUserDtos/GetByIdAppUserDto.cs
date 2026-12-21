using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirBnB.Dtos.AppUserDtos
{
    public class GetByIdAppUserDto
    {
        public string AppUserId { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Country { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ProfileImageUrl { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
