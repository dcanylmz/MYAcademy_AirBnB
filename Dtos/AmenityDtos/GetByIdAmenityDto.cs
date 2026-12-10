namespace MYAcademy_AirBnB.Dtos.AmenityDtos
{
    public class GetByIdAmenityDto
    {
        public string AmenityId { get; set; }
        public string AmenityName { get; set; }
        public string AmenityIcon { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
