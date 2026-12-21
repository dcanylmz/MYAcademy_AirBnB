using MYAcademy_AirBnB.Dtos.ReservationDtos;

namespace MYAcademy_AirBnB.Services.Abstract
{
    public interface IEmailService
    {
        Task SendReservationConfirmationAsync(ResultReservationDto reservation);
    }
}
