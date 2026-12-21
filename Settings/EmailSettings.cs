namespace MYAcademy_AirBnB.Settings
{
    // Rezervasyon onay e-postası (bonus). Host boşsa e-posta gönderilmez, sadece loglanır.
    // Şifre user-secrets ile girilmelidir: dotnet user-secrets set "EmailSettings:Password" "..."
    public class EmailSettings
    {
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; } = 587;
        public bool EnableSsl { get; set; } = true;
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FromAddress { get; set; } = string.Empty;
        public string FromName { get; set; } = "Stayora";

        public bool IsConfigured => !string.IsNullOrWhiteSpace(Host) && !string.IsNullOrWhiteSpace(FromAddress);
    }
}
