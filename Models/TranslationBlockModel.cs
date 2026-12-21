namespace MYAcademy_AirBnB.Models
{
    // _TranslationBlock partial'ının modeli: hangi Türkçe alanın EN/DE çevirisi girilecek?
    public class TranslationBlockModel
    {
        public List<TranslationField> Fields { get; set; } = new();
    }

    public class TranslationField
    {
        public string Key { get; set; } = string.Empty;            // AI isteğindeki alan adı
        public string Label { get; set; } = string.Empty;          // Görünen etiket
        public string Property { get; set; } = string.Empty;       // ör. "NameTranslations"
        public string SourceSelector { get; set; } = string.Empty; // Türkçe kaynak input'u, ör. "#CategoryName"
        public Dictionary<string, string>? Values { get; set; }
        public bool Multiline { get; set; }
    }
}
