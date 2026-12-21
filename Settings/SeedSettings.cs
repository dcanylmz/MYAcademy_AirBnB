namespace MYAcademy_AirBnB.Settings
{
    public class SeedSettings
    {
        // true ise veritabanında hiç konaklama yokken 192 kayıtlık İstanbul örnek verisi yüklenir
        public bool SeedDemoDataWhenEmpty { get; set; } = true;
        public string AdminUserName { get; set; } = "admin";
        public string AdminPassword { get; set; } = "Stayora123!";
    }
}
