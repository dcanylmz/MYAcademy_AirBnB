using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirBnB.Entities;
using MYAcademy_AirBnB.Enums;
using MYAcademy_AirBnB.Services.Concrete;
using MYAcademy_AirBnB.Settings;

namespace MYAcademy_AirBnB.Data
{
    // İstanbul için örnek veri: 6 kategori, 8 bölge, 12 olanak, 25 konaklama,
    // 30 müşteri, 50 rezervasyon, 60 yorum, 1 admin = 192 kayıt.
    // Kayıtlar birbirine bağlıdır (House → Category/District/Amenities, Reservation/Review → House/AppUser).
    public partial class DataSeeder
    {
        private readonly MongoContext _db;
        private readonly SeedSettings _settings;
        private readonly ILogger<DataSeeder> _logger;

        public DataSeeder(MongoContext db, IOptions<SeedSettings> settings, ILogger<DataSeeder> logger)
        {
            _db = db;
            _settings = settings.Value;
            _logger = logger;
        }

        // ------------------------------------------------------------------
        // Bonus: MongoDB index'leri (sık kullanılan sorgular için)
        // ------------------------------------------------------------------
        public async Task EnsureIndexesAsync()
        {
            await _db.Houses.Indexes.CreateManyAsync(new[]
            {
                new CreateIndexModel<House>(Builders<House>.IndexKeys.Ascending(x => x.DistrictId)),
                new CreateIndexModel<House>(Builders<House>.IndexKeys.Ascending(x => x.CategoryId)),
                new CreateIndexModel<House>(Builders<House>.IndexKeys.Ascending(x => x.IsActive).Ascending(x => x.IsFeatured)),
                new CreateIndexModel<House>(Builders<House>.IndexKeys.Ascending(x => x.PricePerNight))
            });
            // Çakışma kontrolü: aynı evin tarih aralığı sorgusu
            await _db.Reservations.Indexes.CreateManyAsync(new[]
            {
                new CreateIndexModel<Reservation>(Builders<Reservation>.IndexKeys.Ascending(x => x.HouseId).Ascending(x => x.CheckInDate).Ascending(x => x.CheckOutDate)),
                new CreateIndexModel<Reservation>(Builders<Reservation>.IndexKeys.Ascending(x => x.AppUserId)),
                new CreateIndexModel<Reservation>(Builders<Reservation>.IndexKeys.Ascending(x => x.Status))
            });
            await _db.Reviews.Indexes.CreateManyAsync(new[]
            {
                new CreateIndexModel<Review>(Builders<Review>.IndexKeys.Ascending(x => x.HouseId).Ascending(x => x.Status)),
                new CreateIndexModel<Review>(Builders<Review>.IndexKeys.Descending(x => x.CreatedDate))
            });
            await _db.AppUsers.Indexes.CreateOneAsync(new CreateIndexModel<AppUser>(Builders<AppUser>.IndexKeys.Ascending(x => x.Email)));
            await _db.Admins.Indexes.CreateOneAsync(new CreateIndexModel<Admin>(
                Builders<Admin>.IndexKeys.Ascending(x => x.UserName), new CreateIndexOptions { Unique = true }));
        }

        // Uygulama açılışında: admin yoksa oluşturulur; hiç konaklama yoksa örnek veri yüklenir.
        public async Task SeedAsync()
        {
            await EnsureAdminAsync();
            if (_settings.SeedDemoDataWhenEmpty && await _db.Houses.CountDocumentsAsync(x => true) == 0)
            {
                await ResetDemoDataAsync();
            }
        }

        private async Task EnsureAdminAsync()
        {
            if (await _db.Admins.CountDocumentsAsync(x => true) > 0) return;
            var admin = new Admin
            {
                UserName = _settings.AdminUserName.Trim().ToLowerInvariant(),
                FullName = "Stayora Admin",
                Email = "admin@stayora.local",
                CreatedDate = DateTime.UtcNow
            };
            admin.PasswordHash = AdminService.HashPassword(admin, _settings.AdminPassword);
            await _db.Admins.InsertOneAsync(admin);
            _logger.LogInformation("Varsayılan admin oluşturuldu: {User}", admin.UserName);
        }

        // Admin panelindeki "Örnek veriyi yeniden yükle" butonu da bu metodu kullanır.
        // DİKKAT: Admin hariç bütün collection'lar temizlenir.
        public async Task ResetDemoDataAsync()
        {
            await _db.Categories.DeleteManyAsync(x => true);
            await _db.Districts.DeleteManyAsync(x => true);
            await _db.Amenities.DeleteManyAsync(x => true);
            await _db.Houses.DeleteManyAsync(x => true);
            await _db.AppUsers.DeleteManyAsync(x => true);
            await _db.Reservations.DeleteManyAsync(x => true);
            await _db.Reviews.DeleteManyAsync(x => true);

            var random = new Random(2026);

            var categories = BuildCategories();
            await _db.Categories.InsertManyAsync(categories);

            var districts = BuildDistricts();
            await _db.Districts.InsertManyAsync(districts);

            var amenities = BuildAmenities();
            await _db.Amenities.InsertManyAsync(amenities);

            var houses = BuildHouses(categories, districts, amenities, random);
            await _db.Houses.InsertManyAsync(houses);

            var users = BuildUsers(random);
            await _db.AppUsers.InsertManyAsync(users);

            var reservations = BuildReservations(houses, users, random);
            await _db.Reservations.InsertManyAsync(reservations);

            var reviews = BuildReviews(houses, users, reservations, random);
            await _db.Reviews.InsertManyAsync(reviews);

            await EnsureAdminAsync();

            _logger.LogInformation(
                "Örnek veri yüklendi: {C} kategori, {D} bölge, {A} olanak, {H} konaklama, {U} müşteri, {R} rezervasyon, {V} yorum.",
                categories.Count, districts.Count, amenities.Count, houses.Count, users.Count, reservations.Count, reviews.Count);
        }

        private static Dictionary<string, string> Tr(string en, string de) => new() { ["en"] = en, ["de"] = de };

        private static string Img(string seed, int w = 1200, int h = 800) => $"https://picsum.photos/seed/stayora-{seed}/{w}/{h}";

        // ------------------------------------------------------------------
        // Rezervasyonlar: tarihler bugüne göre üretilir, böylece veri hep "güncel" görünür.
        // Aynı evde tarih çakışması olmaz; geçmiş rezervasyonlar tamamlanmış/iptal,
        // gelecektekiler beklemede/onaylı olur. Eski rezervasyonların gecelik fiyatı
        // evin bugünkü fiyatından düşüktür: "geçmiş fiyatın korunması" bu şekilde görülebilir.
        // ------------------------------------------------------------------
        private static List<Reservation> BuildReservations(List<House> houses, List<AppUser> users, Random random)
        {
            var today = ReservationService.ToDay(DateTime.Now);
            var list = new List<Reservation>();
            var booked = houses.ToDictionary(h => h.HouseId, _ => new List<(DateTime In, DateTime Out)>());

            int attempts = 0;
            while (list.Count < 50 && attempts < 5000)
            {
                attempts++;
                var house = houses[random.Next(houses.Count)];
                var user = users[random.Next(users.Count)];
                var checkIn = today.AddDays(random.Next(-200, 75));
                var nights = random.Next(2, 8);
                var checkOut = checkIn.AddDays(nights);

                if (booked[house.HouseId].Any(b => b.In < checkOut && b.Out > checkIn)) continue;

                ReservationStatus status;
                PaymentStatus payment;
                if (checkOut <= today)
                {
                    status = random.NextDouble() < 0.86 ? ReservationStatus.Completed : ReservationStatus.Canceled;
                    payment = status == ReservationStatus.Completed ? PaymentStatus.Paid
                        : (random.NextDouble() < 0.5 ? PaymentStatus.Refunded : PaymentStatus.Unpaid);
                }
                else if (checkIn <= today)
                {
                    status = ReservationStatus.Confirmed;
                    payment = PaymentStatus.Paid;
                }
                else
                {
                    var p = random.NextDouble();
                    status = p < 0.55 ? ReservationStatus.Confirmed : p < 0.9 ? ReservationStatus.Pending : ReservationStatus.Canceled;
                    payment = status == ReservationStatus.Confirmed
                        ? (random.NextDouble() < 0.6 ? PaymentStatus.Paid : PaymentStatus.Unpaid)
                        : status == ReservationStatus.Canceled && random.NextDouble() < 0.5 ? PaymentStatus.Refunded : PaymentStatus.Unpaid;
                }

                // 4 aydan eski rezervasyonlar eski (daha düşük) fiyattan yapılmış
                var price = checkIn < today.AddDays(-120) ? Math.Round(house.PricePerNight * 0.9m / 50m) * 50m : house.PricePerNight;
                var guests = Math.Max(1, Math.Min(house.GuestCapacity, random.Next(1, house.GuestCapacity + 1)));

                if (status != ReservationStatus.Canceled) booked[house.HouseId].Add((checkIn, checkOut));

                list.Add(new Reservation
                {
                    HouseId = house.HouseId,
                    AppUserId = user.AppUserId,
                    CheckInDate = checkIn,
                    CheckOutDate = checkOut,
                    GuestCount = guests,
                    PricePerNight = price,
                    TotalPrice = price * nights,
                    Status = status,
                    PaymentStatus = payment,
                    CreatedDate = checkIn.AddDays(-random.Next(5, 45)).AddHours(random.Next(8, 22))
                });
            }
            return list;
        }

        private static List<Review> BuildReviews(List<House> houses, List<AppUser> users, List<Reservation> reservations, Random random)
        {
            var reviews = new List<Review>();
            var now = DateTime.UtcNow;

            // Önce tamamlanmış konaklamalara yorum: müşteri ve ev gerçekten eşleşir
            foreach (var r in reservations.Where(x => x.Status == ReservationStatus.Completed).OrderBy(x => x.CheckOutDate))
            {
                if (reviews.Count >= 38) break;
                var rating = PickRating(random);
                var created = r.CheckOutDate.AddDays(random.Next(1, 6)).AddHours(random.Next(9, 22));
                if (created > now) created = now.AddHours(-random.Next(2, 48));
                reviews.Add(NewReview(r.HouseId, r.AppUserId, rating, created, random));
            }

            // Kalan yorumlar: geçmiş konaklamalardan (sistem öncesi kayıtlar)
            while (reviews.Count < 60)
            {
                var house = houses[random.Next(houses.Count)];
                var user = users[random.Next(users.Count)];
                var rating = PickRating(random);
                var created = now.AddDays(-random.Next(1, 240)).AddHours(-random.Next(0, 12));
                reviews.Add(NewReview(house.HouseId, user.AppUserId, rating, created, random));
            }

            // Moderasyon durumları: çoğu onaylı, bazıları beklemede, birkaçı reddedilmiş/gizli
            var ordered = reviews.OrderByDescending(x => x.CreatedDate).ToList();
            for (int i = 0; i < 6; i++) ordered[i].Status = ReviewStatus.Pending;
            var lowRated = ordered.Skip(6).Where(x => x.Rating <= 2).Take(2).ToList();
            foreach (var r in lowRated) { r.Status = ReviewStatus.Rejected; r.IsActive = false; }
            var hidden = ordered.Skip(10).FirstOrDefault(x => x.Status == ReviewStatus.Approved && x.Rating == 3);
            if (hidden != null) hidden.IsActive = false;
            return reviews;
        }

        private static Review NewReview(string houseId, string userId, int rating, DateTime created, Random random)
        {
            var pool = rating switch
            {
                5 => FiveStar,
                4 => FourStar,
                3 => ThreeStar,
                2 => TwoStar,
                _ => OneStar
            };
            return new Review
            {
                HouseId = houseId,
                AppUserId = userId,
                Rating = rating,
                Comment = pool[random.Next(pool.Length)],
                CreatedDate = created,
                Status = ReviewStatus.Approved,
                IsActive = true
            };
        }

        private static int PickRating(Random random)
        {
            var p = random.NextDouble();
            return p < 0.46 ? 5 : p < 0.76 ? 4 : p < 0.88 ? 3 : p < 0.95 ? 2 : 1;
        }
    }
}
