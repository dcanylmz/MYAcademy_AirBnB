namespace MYAcademy_AirBnB.Dtos.ReservationDtos
{
    // Tarih bazlı ücret hesabı (ziyaretçi detay sayfası ve admin formu)
    public class PriceQuoteDto
    {
        public bool IsValid { get; set; }
        public bool IsAvailable { get; set; }
        public int Nights { get; set; }
        public decimal PricePerNight { get; set; }
        public decimal TotalPrice { get; set; }
        public List<string> Errors { get; set; } = new();
    }
}
