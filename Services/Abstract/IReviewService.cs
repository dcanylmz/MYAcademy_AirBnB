using MYAcademy_AirBnB.Dtos.ReviewDtos;
using MYAcademy_AirBnB.Enums;

namespace MYAcademy_AirBnB.Services.Abstract
{
    public interface IReviewService
    {
        Task<List<ResultReviewDto>> GetAllReviewsAsync();
        Task<List<ResultReviewWithAppUsersDto>> GetAllReviewsWithAppUsersAsync();
        Task<List<ResultReviewWithAppUsersDto>> GetPublishedReviewsAsync(string? houseId = null, int? limit = null);
        Task CreateReviewAsync(CreateReviewDto createReviewDto);
        Task UpdateReviewAsync(UpdateReviewDto updateReviewDto);
        Task DeleteReviewAsync(string id);
        Task<GetByIdReviewDto> GetByIdReviewAsync(string id);
        Task SetStatusAsync(string id, ReviewStatus status);
        Task SetVisibilityAsync(string id, bool isActive);
        Task<double> GetAverageRatingAsync();
        Task<long> GetPublishedReviewCountAsync();
        Task<long> GetTotalReviewCountAsync();
        Task<long> GetLast30DaysReviewCountAsync();
        Task<ReviewStatisticsDto> GetStatisticsAsync();
        Task<Dictionary<string, (double Average, int Count)>> GetRatingsByHouseAsync();
        Task<List<(int Rating, string Comment)>> GetCommentsForAnalysisAsync(string? houseId, int limit = 60);
    }
}
