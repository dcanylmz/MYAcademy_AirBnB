using MYAcademy_AirBnB.Dtos.AmenityDtos;

namespace MYAcademy_AirBnB.Services.Abstract
{
    public interface IAmenityService
    {
        Task<List<ResultAmenityDto>> GetAllAmenitiesAsync();
        Task<GetByIdAmenityDto> GetByIdAmenityAsync(string id);

        Task CreateAmenityAsync(CreateAmenityDto createAmenityDto);
        Task DeleteAmenityAsync(string id);
        Task UpdateAmenityAsync(UpdateAmenityDto updateAmenityDto);
        Task<long> GetHouseCountAsync(string amenityId);
    }
}
