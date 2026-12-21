using MYAcademy_AirBnB.Entities;

namespace MYAcademy_AirBnB.Services.Abstract
{
    public interface IAdminService
    {
        Task<Admin?> ValidateCredentialsAsync(string userName, string password);
        Task<bool> ChangePasswordAsync(string adminId, string currentPassword, string newPassword);
        Task<Admin?> GetByIdAsync(string adminId);
    }
}
