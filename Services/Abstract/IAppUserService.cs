using MYAcademy_AirBnB.Dtos.AppUserDtos;
using MYAcademy_AirBnB.Dtos.CategoryDtos;

namespace MYAcademy_AirBnB.Services.Abstract
{
    public interface IAppUserService
    {
        Task<List<ResultAppUserDto>> GetAllAppUsersAsync();
        Task<GetByIdAppUserDto> GetByIdAppUserAsync(string id);

        Task CreateAppUserAsync(CreateAppUserDto createAppUserDto);
        Task DeleteAppUserAsync(string id);
        Task UpdateAppUserAsync(UpdateAppUserDto updateAppUserDto);
    }
}
