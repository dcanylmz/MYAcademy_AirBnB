using MYAcademy_AirBnB.Dtos.Common;
using MYAcademy_AirBnB.Dtos.ReservationDtos;
using MYAcademy_AirBnB.Enums;

namespace MYAcademy_AirBnB.Services.Abstract
{
    public interface IReservationService
    {
        Task<List<ResultReservationDto>> GetAllWithDetailsAsync(ReservationFilterDto? filter = null);
        Task<ResultReservationDto?> GetDetailAsync(string id);
        Task<GetByIdReservationDto?> GetByIdAsync(string id);
        Task<List<ResultReservationDto>> GetByUserAsync(string appUserId);
        Task<OperationResult> CreateAsync(CreateReservationDto dto, bool allowInactiveHouse = true);
        Task<OperationResult> UpdateAsync(UpdateReservationDto dto);
        Task<OperationResult> ChangeStatusAsync(string id, ReservationStatus status);
        Task ChangePaymentStatusAsync(string id, PaymentStatus paymentStatus);
        Task DeleteAsync(string id);
        Task<bool> IsAvailableAsync(string houseId, DateTime checkIn, DateTime checkOut, string? excludeReservationId = null);
        Task<PriceQuoteDto> GetQuoteAsync(string houseId, DateTime checkIn, DateTime checkOut, int guests, string? excludeReservationId = null);
        Task<List<(DateTime CheckIn, DateTime CheckOut)>> GetBookedRangesAsync(string houseId);
        Task<List<ResultReservationDto>> GetInRangeAsync(DateTime from, DateTime to);
        Task<List<ResultReservationDto>> GetUpcomingAsync(int days = 7);
        Task<long> CountPendingAsync();
    }
}
