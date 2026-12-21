namespace MYAcademy_AirBnB.Dtos.ReviewDtos
{
    public class ReviewStatisticsDto
    {
        public long TotalCount { get; set; }
        public long ApprovedCount { get; set; }
        public long PendingCount { get; set; }
        public long HiddenCount { get; set; }          // pasif ya da reddedilmiş
        public double AverageRating { get; set; }      // onaylı + görünür yorumlar
        public double PositiveRatio { get; set; }      // 4-5 puanlı onaylı yorum oranı (%)
        public long Last30DaysCount { get; set; }
        public double Last30DaysAverage { get; set; }
        public double Last30DaysPositiveRatio { get; set; }

        // Puan dağılımı: index 0 → 1 yıldız, index 4 → 5 yıldız (onaylı yorumlar)
        public long[] Distribution { get; set; } = new long[5];
    }
}
