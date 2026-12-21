using MYAcademy_AirBnB.Dtos.AmenityDtos;
using MYAcademy_AirBnB.Dtos.CategoryDtos;
using MYAcademy_AirBnB.Dtos.Common;
using MYAcademy_AirBnB.Dtos.StayDtos;

namespace MYAcademy_AirBnB.Services.Abstract
{
    public interface IStayService
    {
        Task<HomePageDto> GetHomeAsync();
        Task<StaySearchResultDto> SearchAsync(StayFilterDto filter);
        Task<StayDetailDto?> GetDetailAsync(string houseId);
        Task<OperationResult> CreateRequestAsync(ReservationRequestDto dto);
        Task<List<ResultCategoryDto>> GetActiveCategoriesAsync();
        Task<List<ResultAmenityDto>> GetActiveAmenitiesAsync();
    }
}
