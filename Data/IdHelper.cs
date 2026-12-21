using MongoDB.Bson;

namespace MYAcademy_AirBnB.Data
{
    public static class IdHelper
    {
        // "1" gibi geçersiz bir ID sorguya girerse MongoDB hata fırlatır.
        // İlişkili sorgulardan önce ID'ler bu metotla süzülür.
        public static bool IsValid(string? id) => !string.IsNullOrWhiteSpace(id) && ObjectId.TryParse(id, out _);

        public static List<string> ValidDistinct(IEnumerable<string?> ids)
            => ids.Where(IsValid).Select(x => x!).Distinct().ToList();
    }
}
