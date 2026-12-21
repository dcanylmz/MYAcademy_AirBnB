using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirBnB.Entities;
using MYAcademy_AirBnB.Settings;

namespace MYAcademy_AirBnB.Data
{
    // Bütün collection'lara tek yerden erişim.
    // Servisler her seferinde "new MongoClient" oluşturmak yerine bu sınıfı DI ile alır.
    // IMongoDatabase Singleton olduğu için bağlantı havuzu uygulama boyunca paylaşılır.
    public class MongoContext
    {
        public MongoContext(IMongoDatabase database, IOptions<MongoDBSettings> options)
        {
            var s = options.Value;
            Database = database;
            Categories = database.GetCollection<Category>(s.CategoryCollectionName);
            Cities = database.GetCollection<City>(s.CityCollectionName);
            Houses = database.GetCollection<House>(s.HouseCollectionName);
            AppUsers = database.GetCollection<AppUser>(s.AppUserCollectionName);
            Reservations = database.GetCollection<Reservation>(s.ReservationCollectionName);
            Reviews = database.GetCollection<Review>(s.ReviewCollectionName);
            Districts = database.GetCollection<District>(s.DistrictCollectionName);
            Amenities = database.GetCollection<Amenity>(s.AmenityCollectionName);
            Admins = database.GetCollection<Admin>(s.AdminCollectionName);
        }

        public IMongoDatabase Database { get; }
        public IMongoCollection<Category> Categories { get; }
        public IMongoCollection<City> Cities { get; }
        public IMongoCollection<House> Houses { get; }
        public IMongoCollection<AppUser> AppUsers { get; }
        public IMongoCollection<Reservation> Reservations { get; }
        public IMongoCollection<Review> Reviews { get; }
        public IMongoCollection<District> Districts { get; }
        public IMongoCollection<Amenity> Amenities { get; }
        public IMongoCollection<Admin> Admins { get; }
    }
}
