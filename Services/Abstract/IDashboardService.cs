using MYAcademy_AirBnB.Dtos.DashboardDtos;

namespace MYAcademy_AirBnB.Services.Abstract
{
    public interface IDashboardService
    {
        Task<DashboardDto> GetDashboardAsync();
    }
}
