using MYAcademy_AirBnB.Dtos.ReservationDtos;

namespace MYAcademy_AirBnB.Services.Abstract
{
    public interface IReportService
    {
        byte[] CreateReservationExcel(List<ResultReservationDto> reservations, string title);
    }
}
