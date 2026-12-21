using MYAcademy_AirBnB.Dtos.AiDtos;

namespace MYAcademy_AirBnB.Services.Abstract
{
    // AI servisi ayrı bir katmanda yönetilir. Sağlayıcı değişirse sadece bu arayüzün
    // yeni bir uygulaması yazılır; controller'lar etkilenmez.
    public interface IAiService
    {
        bool IsConfigured { get; }

        Task<AiResult<AssistantCriteriaDto>> ParseStayRequestAsync(string query, IEnumerable<string> districts,
            IEnumerable<string> categories, IEnumerable<string> amenities, string language);

        Task<AiResult<string>> ExplainRecommendationsAsync(string query, IEnumerable<string> houseSummaries, string language);

        Task<AiResult<ReviewAnalysisDto>> AnalyzeReviewsAsync(IEnumerable<(int Rating, string Comment)> reviews, string? houseTitle, string language);

        Task<AiResult<string>> GenerateHouseDescriptionAsync(HouseDescriptionRequestDto request, string language);

        Task<AiResult<string>> GenerateManagementReportAsync(string statisticsJson, string language);

        Task<AiResult<Dictionary<string, Dictionary<string, string>>>> TranslateAsync(Dictionary<string, string> turkishFields, IEnumerable<string> targetLanguages);
    }
}
