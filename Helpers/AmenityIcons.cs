namespace MYAcademy_AirBnB.Helpers
{
    // Olanak ikonlarının TEK listesi.
    // Create, Update ve List sayfaları ikonları buradan okur.
    // Yeni ikon eklemek için bu diziye bir satır eklemen yeterli; üç sayfa da otomatik güncellenir.
    public static class AmenityIcons
    {
        // Key   → veritabanına kaydedilen değer (Amenity.AmenityIcon)
        // Label → formda ikonun altında görünen ad
        // Svg   → ikonun çizimi
        public static readonly (string Key, string Label, string Svg)[] All =
        {
            ("wifi",      "Wi-Fi",         "<path d='M2.5 9a14 14 0 0119 0M5.5 12.5a9.5 9.5 0 0113 0M8.5 16a5 5 0 017 0'/><circle cx='12' cy='19' r='1'/>"),
            ("kitchen",   "Mutfak",        "<path d='M7 3v8M5 3v4a2 2 0 004 0V3M7 11v10M17 3c-2 0-3 2.5-3 6s1 4 3 4v8'/>"),
            ("parking",   "Otopark",       "<rect x='4' y='3.5' width='16' height='17' rx='3'/><path d='M10 16.5v-9h3a2.8 2.8 0 010 5.6h-3'/>"),
            ("ac",        "Klima",         "<path d='M12 3v18M4.2 7.5l15.6 9M4.2 16.5l15.6-9M9.5 4.5L12 6.5l2.5-2M9.5 19.5L12 17.5l2.5 2'/>"),
            ("heating",   "Isıtma",        "<path d='M12 21c-3.6 0-6-2.4-6-5.6 0-3.2 2.4-5 3.6-7.9.6 1.6 1.6 2.5 2.4 2.9.3-2.6 1.4-5.1 3.4-6.9.4 3 3.6 5.3 3.6 9.6 0 3.6-2.6 7.9-7 7.9z'/>"),
            ("washer",    "Çamaşır M.",    "<rect x='4' y='3' width='16' height='18' rx='2'/><circle cx='12' cy='13' r='4.5'/><path d='M7.5 6.5h1M10.5 6.5h1'/>"),
            ("tv",        "TV",            "<rect x='3' y='5' width='18' height='12' rx='2'/><path d='M8 21h8M12 17v4'/>"),
            ("workspace", "Çalışma Alanı", "<rect x='5' y='5' width='14' height='10' rx='1.5'/><path d='M2.5 19h19'/>"),
            ("pool",      "Havuz",         "<path d='M8 15V5.5a2 2 0 014 0M16 15V5.5a2 2 0 00-4 0M8 9h8M8 12.5h8M3 18c1.5-1 3-1 4.5 0s3 1 4.5 0 3-1 4.5 0 3 1 4.5 0'/>"),
            ("pets",      "Evcil Hayvan",  "<circle cx='7' cy='10' r='1.6'/><circle cx='10.5' cy='6.5' r='1.6'/><circle cx='14.5' cy='6.5' r='1.6'/><circle cx='18' cy='10' r='1.6'/><path d='M12 12c-2.5 0-5 3.5-5 5.5 0 1.6 1.3 2.5 2.8 2.5 1 0 1.5-.5 2.2-.5s1.2.5 2.2.5c1.5 0 2.8-.9 2.8-2.5 0-2-2.5-5.5-5-5.5z'/>"),
            ("elevator",  "Asansör",       "<rect x='5' y='3' width='14' height='18' rx='2'/><path d='M9.5 9.5L12 7l2.5 2.5M9.5 14.5L12 17l2.5-2.5'/>"),
            ("breakfast", "Kahvaltı",      "<path d='M5 9h11v5a5 5 0 01-5 5h-1a5 5 0 01-5-5V9zM16 10.5h1.5a2.5 2.5 0 010 5H16M8 3.5v2.5M11 3.5v2.5'/>")
        };

        // Anahtara göre SVG'yi döndürür. Bilinmeyen ya da boş anahtar gelirse kesikli boş daire döner (sayfa hata vermez).
        public static string GetSvg(string? key)
            => All.FirstOrDefault(x => x.Key == key).Svg ?? "<circle cx='12' cy='12' r='8' stroke-dasharray='2 3'/>";

        // Anahtara göre görünen adı döndürür. Bulunamazsa "—".
        public static string GetLabel(string? key)
            => All.FirstOrDefault(x => x.Key == key).Label ?? "—";
    }
}