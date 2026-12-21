using MYAcademy_AirBnB.Dtos.DistrictDtos;

namespace MYAcademy_AirBnB.Services.Abstract
{
    public interface IDistrictService
    {
        Task<List<ResultDistrictDto>> GetAllDistrictsAsync();
        Task<List<ResultDistrictDto>> GetAllDistrictsWithStatsAsync();
        Task<GetByIdDistrictDto> GetByIdDistrictAsync(string id);
        Task CreateDistrictAsync(CreateDistrictDto createDistrictDto);
        Task UpdateDistrictAsync(UpdateDistrictDto updateDistrictDto);
        Task DeleteDistrictAsync(string id);
        Task<long> GetHouseCountAsync(string districtId);
    }
}
