using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using MYAcademy_AirBnB.Dtos.ReservationDtos;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;
using MYAcademy_AirBnB.Settings;

namespace MYAcademy_AirBnB.Services.Concrete
{
    // Bonus: rezervasyon onaylandığında müşteriye e-posta gönderilir.
    // SMTP ayarı yoksa e-posta gönderilmez, sadece loglanır; uygulama çalışmaya devam eder.
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<EmailSettings> settings, ILogger<EmailService> logger)
        {
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task SendReservationConfirmationAsync(ResultReservationDto r)
        {
            if (!_settings.IsConfigured)
            {
                _logger.LogInformation("SMTP ayarlanmadığı için onay e-postası gönderilmedi ({Email}).", r.CustomerEmail);
                return;
            }

            var subject = $"Stayora – Rezervasyonunuz onaylandı / Your booking is confirmed (#{Short(r.ReservationId)})";
            var body = $@"
<div style=""font-family:Arial,sans-serif;max-width:560px;margin:auto;color:#16202A"">
  <h2 style=""color:#A87322"">Stayora</h2>
  <p>Merhaba {WebUtility.HtmlEncode(r.CustomerName)},</p>
  <p>Rezervasyonunuz <b>onaylandı</b>. / Your booking has been <b>confirmed</b>.</p>
  <table style=""border-collapse:collapse;width:100%"">
    <tr><td style=""padding:6px 0;color:#6B7280"">Konaklama / Stay</td><td><b>{WebUtility.HtmlEncode(r.HouseTitle)}</b> ({WebUtility.HtmlEncode(r.DistrictName)}, İstanbul)</td></tr>
    <tr><td style=""padding:6px 0;color:#6B7280"">Giriş / Check-in</td><td>{r.CheckInDate:dd.MM.yyyy}</td></tr>
    <tr><td style=""padding:6px 0;color:#6B7280"">Çıkış / Check-out</td><td>{r.CheckOutDate:dd.MM.yyyy}</td></tr>
    <tr><td style=""padding:6px 0;color:#6B7280"">Gece / Nights</td><td>{r.NightCount}</td></tr>
    <tr><td style=""padding:6px 0;color:#6B7280"">Misafir / Guests</td><td>{r.GuestCount}</td></tr>
    <tr><td style=""padding:6px 0;color:#6B7280"">Toplam / Total</td><td><b>{r.TotalPrice:N0} ₺</b></td></tr>
  </table>
  <p style=""color:#6B7280;font-size:13px"">Rezervasyon no / Booking no: #{Short(r.ReservationId)}</p>
</div>";

            using var message = new MailMessage
            {
                From = new MailAddress(_settings.FromAddress, _settings.FromName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            message.To.Add(r.CustomerEmail!);

            using var client = new SmtpClient(_settings.Host, _settings.Port)
            {
                EnableSsl = _settings.EnableSsl,
                Credentials = string.IsNullOrEmpty(_settings.UserName)
                    ? CredentialCache.DefaultNetworkCredentials
                    : new NetworkCredential(_settings.UserName, _settings.Password)
            };
            await client.SendMailAsync(message);
            _logger.LogInformation("Onay e-postası gönderildi: {Email}", r.CustomerEmail);
        }

        private static string Short(string id) => id.Length > 6 ? id[^6..].ToUpperInvariant() : id;
    }
}
