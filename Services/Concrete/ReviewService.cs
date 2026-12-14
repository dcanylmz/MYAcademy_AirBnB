using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirBnB.Dtos.ReviewDtos;
using MYAcademy_AirBnB.Entities;
using MYAcademy_AirBnB.Enums;
using MYAcademy_AirBnB.Services.Abstract;
using MYAcademy_AirBnB.Settings;

namespace MYAcademy_AirBnB.Services.Concrete
{
    public class ReviewService : IReviewService
    {
        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMapper _mapper;


        public ReviewService(IMapper mapper, IOptions<MongoDBSettings> mongoDbSettings)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var MongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _reviewCollection = MongoDatabase.GetCollection<Review>(mongoDbSettings.Value.ReviewCollectionName);
            _appUserCollection = MongoDatabase.GetCollection<AppUser>(mongoDbSettings.Value.AppUserCollectionName);
            _houseCollection = MongoDatabase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);
            _mapper = mapper;
        }

        public async Task CreateReviewAsync(CreateReviewDto createReviewDto)
        {
            var value = _mapper.Map<Review>(createReviewDto);
            await _reviewCollection.InsertOneAsync(value);
        }

        public async Task DeleteReviewAsync(string id)
        {
            await _reviewCollection.DeleteOneAsync(x => x.ReviewId == id);
        }

        public async Task<List<ResultReviewDto>> GetAllReviewsAsync()
        {
            var values = await _reviewCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultReviewDto>>(values);
        }

        public async Task<List<ResultReviewWithAppUsersDto>> GetAllReviewsWithAppUsersAsync()
        {
            var reviews = await _reviewCollection.Find(x => true).ToListAsync();

            // --- Kullanıcılar ---
            var userIds = reviews
                .Select(x => x.AppUserId)
                .Where(id => ObjectId.TryParse(id, out _))
                .Distinct()
                .ToList();

            var users = await _appUserCollection
                .Find(x => userIds.Contains(x.AppUserId))
                .ToListAsync();

            // Bu sefer değer olarak sadece adı değil, kullanıcının kendisini tutuyoruz.
            // Çünkü hem FirstName hem LastName lazım.
            var userDict = users.ToDictionary(x => x.AppUserId);

            // --- Evler ---
            var houseIds = reviews
                .Select(x => x.HouseId)
                .Where(id => ObjectId.TryParse(id, out _))
                .Distinct()
                .ToList();

            var houses = await _houseCollection
                .Find(x => houseIds.Contains(x.HouseId))
                .ToListAsync();

            var houseTitles = houses.ToDictionary(x => x.HouseId, x => x.Title);

            // --- Birleştir ---
            var values = _mapper.Map<List<ResultReviewWithAppUsersDto>>(reviews);
            foreach (var item in values)
            {
                var user = userDict.GetValueOrDefault(item.AppUserId ?? "");
                item.FirstName = user?.FirstName ?? "Bilinmeyen";
                item.LastName = user?.LastName ?? "kullanıcı";

                item.HouseTitle = houseTitles.GetValueOrDefault(item.HouseId ?? "", "Bilinmeyen konaklama");
            }

            return values;
        }



        public async Task<double> GetAverageRatingAsync()
        {
            var values = await _reviewCollection.Find(x => x.IsActive && x.Status == ReviewStatus.Approved).ToListAsync();

            // Onaylı yorum yoksa Average() exception fırlatır, bu yüzden 0 döndürüyoruz
            if (!values.Any())
                return 0;
            return Math.Round(values.Average(x => x.Rating), 1);
        }

        public async Task<GetByIdReviewDto> GetByIdReviewAsync(string id)
        {
            var value = await _reviewCollection.Find(x => x.ReviewId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdReviewDto>(value);
        }

        public async Task<long> GetLast30DaysReviewCountAsync()
        {
            var last30Days = DateTime.UtcNow.AddDays(-30);
            return await _reviewCollection.CountDocumentsAsync(x => x.CreatedDate >= last30Days);
        }

        public async Task<long> GetPublishedReviewCountAsync()
        {
            return await _reviewCollection.CountDocumentsAsync(x => x.IsActive == true && x.Status == ReviewStatus.Approved);
        }

        public async Task<long> GetTotalReviewCountAsync()
        {
            return await _reviewCollection.CountDocumentsAsync(x => true);
        }

        public async Task UpdateReviewAsync(UpdateReviewDto updateReviewDto)
        {
            var value = _mapper.Map<Review>(updateReviewDto);
            await _reviewCollection.ReplaceOneAsync(x => x.ReviewId == updateReviewDto.ReviewId, value);
        }
    }
}
