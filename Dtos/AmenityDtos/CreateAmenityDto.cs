namespace MYAcademy_AirBnB.Dtos.AmenityDtos
{
    public class CreateAmenityDto
    {
        public string AmenityName { get; set; }
        public string AmenityIcon { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
