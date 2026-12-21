using System.ComponentModel.DataAnnotations;
using System.Reflection;
using MYAcademy_AirBnB.Enums;

namespace MYAcademy_AirBnB.Helpers
{
    // View'larda tekrar eden küçük görsel kararlar tek yerde
    public static class UiHelper
    {
        // Enum'un [Display(Name)] değeri; view'da @L[UiHelper.EnumText(x)] ile çevrilir
        public static string EnumText(Enum value)
        {
            var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
            return member?.GetCustomAttribute<DisplayAttribute>()?.Name ?? value.ToString();
        }

        public static string StatusBadge(ReservationStatus status) => status switch
        {
            ReservationStatus.Confirmed => "b-ok",
            ReservationStatus.Pending => "b-wait",
            ReservationStatus.Completed => "b-done",
            _ => "b-cancel"
        };

        public static string ReviewBadge(ReviewStatus status, bool isActive) =>
            !isActive ? "b-done" : status switch
            {
                ReviewStatus.Approved => "b-ok",
                ReviewStatus.Pending => "b-wait",
                _ => "b-cancel"
            };

        public static string PaymentClass(PaymentStatus status) => status switch
        {
            PaymentStatus.Paid => "p-paid",
            PaymentStatus.Refunded => "p-refund",
            _ => "p-wait"
        };

        public static string SegmentClass(CustomerSegment segment) => segment switch
        {
            CustomerSegment.Vip => "pill-vip",
            CustomerSegment.Loyal => "pill-loyal",
            CustomerSegment.Standard => "pill-standard",
            _ => "pill-new"
        };

        public static string ShortId(string? id) =>
            string.IsNullOrEmpty(id) ? "—" : "#" + (id.Length > 6 ? id[^6..] : id).ToUpperInvariant();

        public static string Initials(string? first, string? last) =>
            ((string.IsNullOrWhiteSpace(first) ? "" : first.Trim()[..1]) + (string.IsNullOrWhiteSpace(last) ? "" : last.Trim()[..1])).ToUpperInvariant();

        // ★★★★☆ — yarım yıldız yok, en yakın tam sayıya yuvarlanır
        public static (int On, int Off) Stars(double rating)
        {
            var on = (int)Math.Round(Math.Clamp(rating, 0, 5), MidpointRounding.AwayFromZero);
            return (on, 5 - on);
        }
    }
}
