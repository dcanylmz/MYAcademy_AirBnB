namespace MYAcademy_AirBnB.Settings
{
    // Google Gemini ayarları. ApiKey asla appsettings.json'a yazılmaz:
    // dotnet user-secrets set "AiSettings:ApiKey" "ANAHTARIN"
    public class AiSettings
    {
        public string ApiKey { get; set; } = string.Empty;
        public string Model { get; set; } = "gemini-3.5-flash-lite";
        public string BaseUrl { get; set; } = "https://generativelanguage.googleapis.com/v1beta";
        public int TimeoutSeconds { get; set; } = 30;

        public bool IsConfigured => !string.IsNullOrWhiteSpace(ApiKey);
    }
}
