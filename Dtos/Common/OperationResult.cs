namespace MYAcademy_AirBnB.Dtos.Common
{
    // İş kuralı içeren işlemlerin sonucu: başarılı mı, değilse hangi kurallar ihlal edildi?
    // Controller bu hataları ModelState'e ekleyip formu tekrar gösterir.
    public class OperationResult
    {
        public bool Succeeded => Errors.Count == 0;
        public List<string> Errors { get; } = new();
        public string? Id { get; set; }

        public static OperationResult Success(string? id = null) => new() { Id = id };

        public static OperationResult Fail(params string[] errors)
        {
            var result = new OperationResult();
            result.Errors.AddRange(errors);
            return result;
        }
    }
}
