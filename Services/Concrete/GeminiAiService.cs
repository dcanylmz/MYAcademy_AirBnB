using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using MYAcademy_AirBnB.Dtos.AiDtos;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;
using MYAcademy_AirBnB.Settings;

namespace MYAcademy_AirBnB.Services.Concrete
{
    // Google Gemini (ücretsiz kotası olan model) ile çalışan AI servisi.
    // • API anahtarı user-secrets'tan okunur, koda/repoya yazılmaz.
    // • Kişisel veri (isim, e-posta, telefon) AI'a GÖNDERİLMEZ; sadece gereken anonim veriler gider.
    // • Her çağrı try/catch içindedir: AI hata verirse AiResult.Fail döner, diğer modüller çalışmaya devam eder.
    public class GeminiAiService : IAiService
    {
        private readonly HttpClient _http;
        private readonly AiSettings _settings;
        private readonly ILogger<GeminiAiService> _logger;
        private readonly IStringLocalizer<SharedResource> _l;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            NumberHandling = JsonNumberHandling.AllowReadingFromString,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public GeminiAiService(HttpClient http, IOptions<AiSettings> settings, ILogger<GeminiAiService> logger,
            IStringLocalizer<SharedResource> localizer)
        {
            _http = http;
            _settings = settings.Value;
            _logger = logger;
            _l = localizer;
        }

        public bool IsConfigured => _settings.IsConfigured;

        private static string LanguageName(string lang) => lang switch
        {
            "en" => "English",
            "de" => "German",
            _ => "Turkish"
        };

        // ------------------------------------------------------------------
        // Senaryo 1: Konaklama asistanı — doğal dil → arama kriterleri (JSON)
        // ------------------------------------------------------------------
        public async Task<AiResult<AssistantCriteriaDto>> ParseStayRequestAsync(string query, IEnumerable<string> districts,
            IEnumerable<string> categories, IEnumerable<string> amenities, string language)
        {
            var prompt = $@"You extract search criteria for an accommodation platform in Istanbul.
Today is {DateTime.Today:yyyy-MM-dd}. The user writes in any language.
Allowed district names: {string.Join(", ", districts)}
Allowed category names: {string.Join(", ", categories)}
Allowed amenity names: {string.Join(", ", amenities)}

Return ONLY a JSON object with these fields (use null when not mentioned):
{{
  ""maxBudgetPerNight"": number (Turkish lira per night; if the user gives a total budget and dates, divide by nights),
  ""guests"": integer,
  ""checkIn"": ""yyyy-MM-dd"",
  ""checkOut"": ""yyyy-MM-dd"",
  ""district"": one of the allowed district names or null,
  ""category"": one of the allowed category names or null,
  ""amenities"": array of allowed amenity names (may be empty),
  ""summary"": short restatement of the request in {LanguageName(language)}
}}
Match names exactly as written in the allowed lists. Convert relative dates (e.g. 'next weekend') to real dates.

User request: """"""{Sanitize(query, 600)}""""""";

            var result = await CallAsync(prompt, json: true, temperature: 0.1);
            if (!result.Success) return AiResult<AssistantCriteriaDto>.Fail(result.Error!);
            try
            {
                var criteria = JsonSerializer.Deserialize<AssistantCriteriaDto>(ExtractJson(result.Data!), JsonOptions);
                return criteria == null
                    ? AiResult<AssistantCriteriaDto>.Fail(_l["AI yanıtı okunamadı."])
                    : AiResult<AssistantCriteriaDto>.Ok(criteria);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "AI kriter JSON'u çözümlenemedi: {Text}", result.Data);
                return AiResult<AssistantCriteriaDto>.Fail(_l["AI yanıtı okunamadı."]);
            }
        }

        public async Task<AiResult<string>> ExplainRecommendationsAsync(string query, IEnumerable<string> houseSummaries, string language)
        {
            var list = houseSummaries.ToList();
            var prompt = $@"You are the friendly booking assistant of Stayora, an accommodation platform in Istanbul.
Answer in {LanguageName(language)}. Use at most 120 words, plain text, no markdown headings.
Recommend the best matching stays from the list below for the guest's request and briefly explain why (budget, capacity, amenities, location).
Only mention stays from the list. If the list is empty, politely say nothing matched and suggest relaxing a filter.

Guest request: """"""{Sanitize(query, 600)}""""""

Matching stays (from our database):
{(list.Count == 0 ? "(none)" : string.Join("\n", list.Select((s, i) => $"{i + 1}. {s}")))}";
            return await CallAsync(prompt, json: false, temperature: 0.5);
        }

        // ------------------------------------------------------------------
        // Senaryo 2: Yorum analizi — duygu, şikâyetler, iyileştirme önerileri
        // ------------------------------------------------------------------
        public async Task<AiResult<ReviewAnalysisDto>> AnalyzeReviewsAsync(IEnumerable<(int Rating, string Comment)> reviews, string? houseTitle, string language)
        {
            var items = reviews.Where(r => !string.IsNullOrWhiteSpace(r.Comment)).Take(60).ToList();
            if (items.Count == 0) return AiResult<ReviewAnalysisDto>.Fail(_l["Analiz edilecek yorum bulunamadı."]);

            var sb = new StringBuilder();
            foreach (var (rating, comment) in items)
                sb.AppendLine($"- [{rating}/5] {Sanitize(comment, 400)}");

            var prompt = $@"You analyse guest reviews of {(string.IsNullOrWhiteSpace(houseTitle) ? "an accommodation platform in Istanbul" : $"the stay \"{Sanitize(houseTitle, 120)}\" in Istanbul")}.
Write all text values in {LanguageName(language)}.
Return ONLY a JSON object:
{{
  ""overallSentiment"": ""positive"" | ""neutral"" | ""negative"",
  ""positivePercent"": integer 0-100,
  ""neutralPercent"": integer 0-100,
  ""negativePercent"": integer 0-100,
  ""summary"": 2-3 sentence summary,
  ""strengths"": up to 5 short items,
  ""complaints"": up to 5 short items (recurring problems),
  ""suggestions"": up to 5 concrete improvement suggestions for the host
}}
The three percentages must add up to 100.

Reviews ({items.Count}):
{sb}";

            var result = await CallAsync(prompt, json: true, temperature: 0.2);
            if (!result.Success) return AiResult<ReviewAnalysisDto>.Fail(result.Error!);
            try
            {
                var analysis = JsonSerializer.Deserialize<ReviewAnalysisDto>(ExtractJson(result.Data!), JsonOptions);
                return analysis == null
                    ? AiResult<ReviewAnalysisDto>.Fail(_l["AI yanıtı okunamadı."])
                    : AiResult<ReviewAnalysisDto>.Ok(analysis);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "AI yorum analizi çözümlenemedi: {Text}", result.Data);
                return AiResult<ReviewAnalysisDto>.Fail(_l["AI yanıtı okunamadı."]);
            }
        }

        // ------------------------------------------------------------------
        // Senaryo 3: İçerik üretimi — admin onaylar (formdaki metni düzenleyip kaydeder)
        // ------------------------------------------------------------------
        public async Task<AiResult<string>> GenerateHouseDescriptionAsync(HouseDescriptionRequestDto r, string language)
        {
            var prompt = $@"Write an appealing listing description for a short-term rental in Istanbul.
Language: {LanguageName(language)}. Length: 90-140 words, 2 short paragraphs, plain text, no markdown, no emojis, no invented facts beyond the data below.
Tone: {(r.Tone == "luxury" ? "elegant and premium" : r.Tone == "family" ? "warm and family friendly" : "warm and inviting")}.

Title: {Sanitize(r.Title, 120)}
Type: {Sanitize(r.CategoryName, 60)}
District: {Sanitize(r.DistrictName, 60)}, Istanbul
Capacity: {r.GuestCapacity} guests, {r.BedroomCount} bedrooms, {r.BedCount} beds, {r.BathroomCount} bathrooms, {r.SquareMeters} m²
Nightly price: {r.PricePerNight:N0} TRY
Amenities: {string.Join(", ", r.Amenities.Select(a => Sanitize(a, 40)))}
Extra notes from the host: {Sanitize(r.Notes, 300)}";
            return await CallAsync(prompt, json: false, temperature: 0.7);
        }

        // ------------------------------------------------------------------
        // Senaryo 4: Yönetim raporu — toplu istatistiklerden performans özeti
        // (sadece toplu sayılar gönderilir, kişisel veri yok)
        // ------------------------------------------------------------------
        public async Task<AiResult<string>> GenerateManagementReportAsync(string statisticsJson, string language)
        {
            var prompt = $@"You are a hospitality business analyst. Using ONLY the aggregated statistics below for Stayora (an accommodation platform in Istanbul, currency TRY),
write a concise management performance report in {LanguageName(language)}.
Structure (use these short section titles in the same language, each followed by 2-4 bullet points starting with '- '):
1) Overview  2) Revenue  3) Occupancy & reservations  4) Guest satisfaction  5) Recommended actions
Plain text only, no markdown symbols other than '- '. Max 250 words. Do not invent numbers.

Statistics (JSON):
{statisticsJson}";
            return await CallAsync(prompt, json: false, temperature: 0.4);
        }

        // ------------------------------------------------------------------
        // Bonus: dinamik içerik çevirisi (TR → EN/DE)
        // ------------------------------------------------------------------
        public async Task<AiResult<Dictionary<string, Dictionary<string, string>>>> TranslateAsync(
            Dictionary<string, string> turkishFields, IEnumerable<string> targetLanguages)
        {
            var fields = turkishFields.Where(x => !string.IsNullOrWhiteSpace(x.Value))
                .ToDictionary(x => x.Key, x => Sanitize(x.Value, 3000));
            if (fields.Count == 0) return AiResult<Dictionary<string, Dictionary<string, string>>>.Fail(_l["Çevrilecek metin yok."]);

            var langs = targetLanguages.Where(x => x is "en" or "de").Distinct().ToList();
            var prompt = $@"Translate the Turkish texts of an Istanbul accommodation website into: {string.Join(", ", langs.Select(l => $"{l} ({LanguageName(l)})"))}.
Keep proper nouns (district and street names) unchanged. Keep the meaning and tone; no explanations.
Return ONLY a JSON object of the form {{ ""<language code>"": {{ ""<field>"": ""translation"" }} }}.

Fields (JSON):
{JsonSerializer.Serialize(fields)}";

            var result = await CallAsync(prompt, json: true, temperature: 0.1);
            if (!result.Success) return AiResult<Dictionary<string, Dictionary<string, string>>>.Fail(result.Error!);
            try
            {
                var data = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(ExtractJson(result.Data!), JsonOptions);
                return data == null
                    ? AiResult<Dictionary<string, Dictionary<string, string>>>.Fail(_l["AI yanıtı okunamadı."])
                    : AiResult<Dictionary<string, Dictionary<string, string>>>.Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "AI çevirisi çözümlenemedi: {Text}", result.Data);
                return AiResult<Dictionary<string, Dictionary<string, string>>>.Fail(_l["AI yanıtı okunamadı."]);
            }
        }

        // ------------------------------------------------------------------
        // Gemini REST çağrısı
        // POST {BaseUrl}/models/{Model}:generateContent   (başlık: x-goog-api-key)
        // ------------------------------------------------------------------
        private async Task<AiResult<string>> CallAsync(string prompt, bool json, double temperature)
        {
            if (!IsConfigured)
                return AiResult<string>.Fail(_l["AI özelliği yapılandırılmamış. Gemini API anahtarını user-secrets ile ekleyin."]);

            try
            {
                var url = $"{_settings.BaseUrl.TrimEnd('/')}/models/{_settings.Model}:generateContent";
                var body = new
                {
                    contents = new[] { new { role = "user", parts = new[] { new { text = prompt } } } },
                    generationConfig = new
                    {
                        temperature,
                        responseMimeType = json ? "application/json" : "text/plain"
                    }
                };

                using var request = new HttpRequestMessage(HttpMethod.Post, url) { Content = JsonContent.Create(body) };
                request.Headers.Add("x-goog-api-key", _settings.ApiKey);

                using var response = await _http.SendAsync(request);
                var raw = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Gemini hata döndürdü ({Status}): {Body}", (int)response.StatusCode, raw);
                    return AiResult<string>.Fail((int)response.StatusCode switch
                    {
                        400 or 401 or 403 => _l["AI isteği reddedildi (HTTP {0}). API anahtarını ve model adını kontrol edin.", (int)response.StatusCode],
                        404 => _l["AI modeli bulunamadı. appsettings.json içindeki model adını kontrol edin."],
                        429 => _l["AI kullanım kotası doldu. Biraz sonra tekrar deneyin."],
                        _ => _l["AI servisi hata döndürdü (HTTP {0}). Lütfen daha sonra tekrar deneyin.", (int)response.StatusCode]
                    });
                }

                using var doc = JsonDocument.Parse(raw);
                var text = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                return string.IsNullOrWhiteSpace(text)
                    ? AiResult<string>.Fail(_l["AI boş bir yanıt döndürdü."])
                    : AiResult<string>.Ok(text.Trim());
            }
            catch (TaskCanceledException)
            {
                return AiResult<string>.Fail(_l["AI servisi zaman aşımına uğradı. Lütfen tekrar deneyin."]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gemini çağrısı başarısız oldu.");
                return AiResult<string>.Fail(ex is HttpRequestException
                    ? _l["AI servisine bağlanılamadı. İnternet bağlantınızı kontrol edin."]
                    : _l["AI yanıtı işlenemedi. Lütfen tekrar deneyin."]);
            }
        }

        // Model bazen JSON'u ```json ... ``` içine sarar; sadece { ... } kısmı alınır
        private static string ExtractJson(string text)
        {
            var start = text.IndexOf('{');
            var end = text.LastIndexOf('}');
            return start >= 0 && end > start ? text[start..(end + 1)] : text;
        }

        // Kullanıcı girdisini kısaltır ve prompt'u bozabilecek tırnakları temizler
        private static string Sanitize(string? value, int max)
        {
            if (string.IsNullOrWhiteSpace(value)) return "-";
            var clean = value.Replace("\"\"\"", "\"").Replace("\r", " ").Trim();
            return clean.Length > max ? clean[..max] : clean;
        }
    }
}
