namespace MYAcademy_AirBnB.Dtos.HouseDtos
{
    public class ResultHouseDto
    {
        public string HouseId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string CategoryId { get; set; }
        public string Address { get; set; }
        public string DistrictId { get; set; }
        public decimal PricePerNight { get; set; }
        public int GuestCapacity { get; set; }
        public int BedroomCount { get; set; }
        public int BedCount { get; set; }
        public int BathroomCount { get; set; }
        public int SquareMeters { get; set; }
        public string ImageUrl { get; set; }
        public string CategoryName { get; set; }
        public string DistrictName { get; set; }

        public List<string> Images { get; set; }
        public List<string> AmenityIds { get; set; }
        public bool IsActive { get; set; }
        public bool IsFeatured { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
