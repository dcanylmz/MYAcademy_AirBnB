namespace MYAcademy_AirBnB.Dtos.HouseDtos
{
    // Create ve Update formları aynı partial view'ı (_HouseForm) kullanır.
    // İki DTO bu arayüzü uyguladığı için partial ikisiyle de çalışır.
    public interface IHouseFormModel
    {
        string Title { get; set; }
        string? Description { get; set; }
        string CategoryId { get; set; }
        string DistrictId { get; set; }
        string? Address { get; set; }
        decimal PricePerNight { get; set; }
        int GuestCapacity { get; set; }
        int BedroomCount { get; set; }
        int BedCount { get; set; }
        int BathroomCount { get; set; }
        int SquareMeters { get; set; }
        string? ImageUrl { get; set; }
        List<string> Images { get; set; }
        List<string> AmenityIds { get; set; }
        double Latitude { get; set; }
        double Longitude { get; set; }
        Dictionary<string, string> TitleTranslations { get; set; }
        Dictionary<string, string> DescriptionTranslations { get; set; }
        bool IsActive { get; set; }
        bool IsFeatured { get; set; }
    }
}
