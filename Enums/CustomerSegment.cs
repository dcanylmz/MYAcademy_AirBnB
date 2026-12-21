using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirBnB.Enums
{
    // Dinamik müşteri segmenti: veritabanında SAKLANMAZ, her seferinde rezervasyonlardan hesaplanır.
    public enum CustomerSegment
    {
        [Display(Name = "Yeni")] New = 0,
        [Display(Name = "Standart")] Standard = 1,
        [Display(Name = "Sadık")] Loyal = 2,
        [Display(Name = "VIP")] Vip = 3
    }

    public static class CustomerSegmentRules
    {
        public const decimal VipSpending = 40000m;
        public const int VipReservations = 3;
        public const decimal LoyalSpending = 15000m;

        public static CustomerSegment Calculate(int reservationCount, decimal totalSpent)
        {
            if (reservationCount == 0) return CustomerSegment.New;
            if (totalSpent >= VipSpending || reservationCount >= VipReservations) return CustomerSegment.Vip;
            if (totalSpent >= LoyalSpending || reservationCount >= 2) return CustomerSegment.Loyal;
            return CustomerSegment.Standard;
        }
    }
}
