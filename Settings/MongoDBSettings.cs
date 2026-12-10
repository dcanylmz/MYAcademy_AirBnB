namespace MYAcademy_AirBnB.Settings
{
    public class MongoDBSettings
    {
        public string ConnectionString { get; set; }
        public string DatabaseName { get; set; }
        public string CategoryCollectionName { get; set; }
        public string CityCollectionName { get; set; }
        public string HouseCollectionName { get; set; }
        public string AppUserCollectionName { get; set; }
        public string ReservationCollectionName { get; set; }
        public string ReviewCollectionName { get; set; }
        public string DistrictCollectionName { get; set; }
        public string AmenityCollectionName { get; set; }

    }
}
