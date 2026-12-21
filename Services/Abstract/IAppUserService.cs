using MYAcademy_AirBnB.Dtos.AppUserDtos;

namespace MYAcademy_AirBnB.Services.Abstract
{
    public interface IAppUserService
    {
        Task<List<ResultAppUserDto>> GetAllAppUsersAsync();
        Task<List<ResultAppUserDto>> GetAllAppUsersWithStatsAsync();
        Task<GetByIdAppUserDto> GetByIdAppUserAsync(string id);
        Task CreateAppUserAsync(CreateAppUserDto createAppUserDto);
        Task DeleteAppUserAsync(string id);
        Task UpdateAppUserAsync(UpdateAppUserDto updateAppUserDto);
        Task<bool> EmailExistsAsync(string email, string? exceptId = null);
    }
}
