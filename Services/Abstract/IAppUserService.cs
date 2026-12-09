using MYAcademy_AirBnB.Dtos.AppUserDtos;

namespace MYAcademy_AirBnB.Services.Abstract
{
    public interface IAppUserService
    {
        Task CreateAppUserAsync(CreateAppUserDto createAppUserDto);
    }
}
