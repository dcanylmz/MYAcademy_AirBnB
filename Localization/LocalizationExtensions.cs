using System.Globalization;

namespace MYAcademy_AirBnB.Localization
{
    public static class LocalizationExtensions
    {
        public static readonly string[] SupportedLanguages = { "tr", "en", "de" };

        // Şu an seçili arayüz dilinin iki harfli kodu: "tr", "en" veya "de"
        public static string CurrentLanguage => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

        // Veritabanından gelen çevrilebilir içerik için:
        // Türkçe asıl alanda durur; diğer diller sözlükte. Çeviri yoksa Türkçe metin gösterilir.
        public static string Localize(this Dictionary<string, string>? translations, string? turkishText)
        {
            var lang = CurrentLanguage;
            if (lang != "tr" && translations != null
                && translations.TryGetValue(lang, out var value)
                && !string.IsNullOrWhiteSpace(value))
            {
                return value;
            }
            return turkishText ?? string.Empty;
        }

        // Formdan gelen sözlükteki boş çevirileri temizler
        public static Dictionary<string, string> CleanTranslations(this Dictionary<string, string>? translations)
        {
            if (translations == null) return new();
            return translations
                .Where(x => SupportedLanguages.Contains(x.Key) && x.Key != "tr" && !string.IsNullOrWhiteSpace(x.Value))
                .ToDictionary(x => x.Key, x => x.Value.Trim());
        }

        // Fiyatlar her dilde Türk lirası olarak gösterilir, sadece sayı biçimi dile göre değişir
        public static string ToTry(this decimal amount)
            => amount.ToString("N0", CultureInfo.CurrentCulture) + " ₺";
    }
}
