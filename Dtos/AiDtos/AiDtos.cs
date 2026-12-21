namespace MYAcademy_AirBnB.Dtos.AiDtos
{
    // AI çağrısının sonucu. Hata olursa uygulama çökmez; Error mesajı kullanıcıya gösterilir.
    public class AiResult<T>
    {
        public bool Success { get; set; }
        public T? Data { get; set; }
        public string? Error { get; set; }

        public static AiResult<T> Ok(T data) => new() { Success = true, Data = data };
        public static AiResult<T> Fail(string error) => new() { Success = false, Error = error };
    }

    // Senaryo 1 — Konaklama asistanı: doğal dil isteğinden çıkarılan kriterler
    public class AssistantCriteriaDto
    {
        public decimal? MaxBudgetPerNight { get; set; }
        public int? Guests { get; set; }
        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }
        public string? District { get; set; }
        public string? Category { get; set; }
        public List<string> Amenities { get; set; } = new();
        public string? Summary { get; set; }
    }

    public class AssistantResponseDto
    {
        public string Query { get; set; } = string.Empty;
        public AssistantCriteriaDto Criteria { get; set; } = new();
        public string? Answer { get; set; }
        public List<Dtos.HouseDtos.ResultHouseDto> Houses { get; set; } = new();
        public string? Error { get; set; }
    }

    // Senaryo 2 — Yorum analizi
    public class ReviewAnalysisDto
    {
        public string OverallSentiment { get; set; } = string.Empty;   // positive | neutral | negative
        public int PositivePercent { get; set; }
        public int NeutralPercent { get; set; }
        public int NegativePercent { get; set; }
        public string Summary { get; set; } = string.Empty;
        public List<string> Strengths { get; set; } = new();
        public List<string> Complaints { get; set; } = new();
        public List<string> Suggestions { get; set; } = new();
    }

    // Senaryo 3 — İçerik üretimi (admin onaylı açıklama)
    public class HouseDescriptionRequestDto
    {
        public string Title { get; set; } = string.Empty;
        public string? CategoryName { get; set; }
        public string? DistrictName { get; set; }
        public int GuestCapacity { get; set; }
        public int BedroomCount { get; set; }
        public int BedCount { get; set; }
        public int BathroomCount { get; set; }
        public int SquareMeters { get; set; }
        public decimal PricePerNight { get; set; }
        public List<string> Amenities { get; set; } = new();
        public string? Notes { get; set; }
        public string Tone { get; set; } = "warm";
    }

    // Bonus — çeviri
    public class TranslateRequestDto
    {
        public Dictionary<string, string> Fields { get; set; } = new();   // alan adı → Türkçe metin
    }
}
