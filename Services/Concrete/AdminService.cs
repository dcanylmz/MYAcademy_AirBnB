using Microsoft.AspNetCore.Identity;
using MongoDB.Driver;
using MYAcademy_AirBnB.Data;
using MYAcademy_AirBnB.Entities;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Services.Concrete
{
    // Admin girişi. Şifreler ASP.NET Core Identity'nin PasswordHasher'ı ile (PBKDF2) hash'lenir;
    // veritabanında asla düz metin şifre tutulmaz.
    public class AdminService : IAdminService
    {
        private readonly IMongoCollection<Admin> _adminCollection;
        private readonly PasswordHasher<Admin> _hasher = new();

        public AdminService(MongoContext context)
        {
            _adminCollection = context.Admins;
        }

        public static string HashPassword(Admin admin, string password) => new PasswordHasher<Admin>().HashPassword(admin, password);

        public async Task<Admin?> ValidateCredentialsAsync(string userName, string password)
        {
            var normalized = (userName ?? "").Trim().ToLowerInvariant();
            var admin = await _adminCollection.Find(x => x.UserName == normalized).FirstOrDefaultAsync();
            if (admin == null || string.IsNullOrEmpty(password)) return null;

            var result = _hasher.VerifyHashedPassword(admin, admin.PasswordHash, password);
            if (result == PasswordVerificationResult.Failed) return null;

            await _adminCollection.UpdateOneAsync(x => x.AdminId == admin.AdminId,
                Builders<Admin>.Update.Set(x => x.LastLoginDate, DateTime.UtcNow));
            return admin;
        }

        public async Task<Admin?> GetByIdAsync(string adminId)
            => IdHelper.IsValid(adminId) ? await _adminCollection.Find(x => x.AdminId == adminId).FirstOrDefaultAsync() : null;

        public async Task<bool> ChangePasswordAsync(string adminId, string currentPassword, string newPassword)
        {
            var admin = await GetByIdAsync(adminId);
            if (admin == null) return false;
            if (_hasher.VerifyHashedPassword(admin, admin.PasswordHash, currentPassword) == PasswordVerificationResult.Failed)
                return false;

            var hash = _hasher.HashPassword(admin, newPassword);
            await _adminCollection.UpdateOneAsync(x => x.AdminId == adminId, Builders<Admin>.Update.Set(x => x.PasswordHash, hash));
            return true;
        }
    }
}
