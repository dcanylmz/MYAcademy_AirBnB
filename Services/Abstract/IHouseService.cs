using MYAcademy_AirBnB.Dtos.HouseDtos;
using MYAcademy_AirBnB.Entities;

namespace MYAcademy_AirBnB.Services.Abstract
{
    public interface IHouseService
    {
        Task<List<ResultHouseDto>> GetAllHousesAsync();
        Task<List<ResultHouseDto>> GetAllHousesWithDetailsAsync();
        Task<List<ResultHouseDto>> EnrichAsync(List<House> houses);
        Task<GetByIdHouseDto> GetByIdHouseAsync(string id);
        Task CreateHouseAsync(CreateHouseDto createHouseDto);
        Task UpdateHouseAsync(UpdateHouseDto updateHouseDto);
        Task<bool> DeleteHouseAsync(string id);
        Task SetPublishedAsync(string id, bool isActive);
        Task SetFeaturedAsync(string id, bool isFeatured);
    }
}
