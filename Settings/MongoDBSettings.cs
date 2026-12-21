namespace MYAcademy_AirBnB.Settings
{
    public class MongoDBSettings
    {
        public string ConnectionString { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = string.Empty;
        public string CategoryCollectionName { get; set; } = "Categories";
        public string CityCollectionName { get; set; } = "Cities";
        public string HouseCollectionName { get; set; } = "Houses";
        public string AppUserCollectionName { get; set; } = "AppUsers";
        public string ReservationCollectionName { get; set; } = "Reservations";
        public string ReviewCollectionName { get; set; } = "Reviews";
        public string DistrictCollectionName { get; set; } = "Districts";
        public string AmenityCollectionName { get; set; } = "Amenities";
        public string AdminCollectionName { get; set; } = "Admins";
    }
}
