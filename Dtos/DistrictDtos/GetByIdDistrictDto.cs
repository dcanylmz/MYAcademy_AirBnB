namespace MYAcademy_AirBnB.Dtos.DistrictDtos
{
    public class GetByIdDistrictDto
    {
        public string DistrictId { get; set; }
        public string DistrictName { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public bool IsShowcase { get; set; }          // vitrin: ana sayfada gösterilsin mi?
        public bool IsActive { get; set; } = true;
    }
}
