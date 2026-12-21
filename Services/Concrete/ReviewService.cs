using AutoMapper;
using MongoDB.Driver;
using MYAcademy_AirBnB.Data;
using MYAcademy_AirBnB.Dtos.ReviewDtos;
using MYAcademy_AirBnB.Entities;
using MYAcademy_AirBnB.Enums;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Services.Concrete
{
    public class ReviewService : IReviewService
    {
        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMapper _mapper;

        public ReviewService(MongoContext context, IMapper mapper)
        {
            _reviewCollection = context.Reviews;
            _appUserCollection = context.AppUsers;
            _houseCollection = context.Houses;
            _mapper = mapper;
        }

        // Sitede yayınlanan yorum: onaylı ve görünür
        private static FilterDefinition<Review> PublishedFilter =>
            Builders<Review>.Filter.Eq(x => x.Status, ReviewStatus.Approved) & Builders<Review>.Filter.Eq(x => x.IsActive, true);

        public async Task CreateReviewAsync(CreateReviewDto createReviewDto)
        {
            var value = _mapper.Map<Review>(createReviewDto);
            if (value.CreatedDate == default) value.CreatedDate = DateTime.UtcNow;
            await _reviewCollection.InsertOneAsync(value);
        }

        public async Task DeleteReviewAsync(string id)
        {
            await _reviewCollection.DeleteOneAsync(x => x.ReviewId == id);
        }

        public async Task<List<ResultReviewDto>> GetAllReviewsAsync()
        {
            var values = await _reviewCollection.Find(x => true).SortByDescending(x => x.CreatedDate).ToListAsync();
            return _mapper.Map<List<ResultReviewDto>>(values);
        }

        // İLİŞKİLİ SORGU: Review → AppUser + House
        // ID'ler toplanır, kullanıcılar ve evler TEK sorguda çekilir ($in), sözlükle eşleştirilir (N+1 yok).
        public async Task<List<ResultReviewWithAppUsersDto>> GetAllReviewsWithAppUsersAsync()
        {
            var reviews = await _reviewCollection.Find(x => true).SortByDescending(x => x.CreatedDate).ToListAsync();
            return await EnrichAsync(reviews);
        }

        public async Task<List<ResultReviewWithAppUsersDto>> GetPublishedReviewsAsync(string? houseId = null, int? limit = null)
        {
            var filter = PublishedFilter;
            if (houseId != null) filter &= Builders<Review>.Filter.Eq(x => x.HouseId, houseId);
            var query = _reviewCollection.Find(filter).SortByDescending(x => x.CreatedDate);
            var reviews = limit.HasValue ? await query.Limit(limit.Value).ToListAsync() : await query.ToListAsync();
            return await EnrichAsync(reviews);
        }

        private async Task<List<ResultReviewWithAppUsersDto>> EnrichAsync(List<Review> reviews)
        {
            var userIds = IdHelper.ValidDistinct(reviews.Select(x => x.AppUserId));
            var houseIds = IdHelper.ValidDistinct(reviews.Select(x => x.HouseId));

            var users = await _appUserCollection.Find(x => userIds.Contains(x.AppUserId)).ToListAsync();
            var houses = await _houseCollection.Find(x => houseIds.Contains(x.HouseId))
                .Project(h => new { h.HouseId, h.Title, h.TitleTranslations, h.ImageUrl })
                .ToListAsync();

            var userDict = users.ToDictionary(x => x.AppUserId);
            var houseDict = houses.ToDictionary(x => x.HouseId);

            var values = _mapper.Map<List<ResultReviewWithAppUsersDto>>(reviews);
            foreach (var item in values)
            {
                var user = userDict.GetValueOrDefault(item.AppUserId ?? "");
                item.FirstName = user?.FirstName ?? "Bilinmeyen";
                item.LastName = user?.LastName ?? "müşteri";
                item.CustomerCountry = user?.Country;

                var house = houseDict.GetValueOrDefault(item.HouseId ?? "");
                item.HouseTitle = house == null ? "Bilinmeyen konaklama" : house.TitleTranslations.Localize(house.Title);
                item.HouseImageUrl = house?.ImageUrl;
            }
            return values;
        }

        public async Task<GetByIdReviewDto> GetByIdReviewAsync(string id)
        {
            if (!IdHelper.IsValid(id)) return null!;
            var value = await _reviewCollection.Find(x => x.ReviewId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdReviewDto>(value);
        }

        public async Task UpdateReviewAsync(UpdateReviewDto updateReviewDto)
        {
            var value = _mapper.Map<Review>(updateReviewDto);
            await _reviewCollection.ReplaceOneAsync(x => x.ReviewId == updateReviewDto.ReviewId, value);
        }

        // Onaylama / gizleme: sadece ilgili alanlar güncellenir (UpdateOne + $set)
        public async Task SetStatusAsync(string id, ReviewStatus status)
        {
            var update = Builders<Review>.Update.Set(x => x.Status, status);
            if (status == ReviewStatus.Approved) update = update.Set(x => x.IsActive, true);
            await _reviewCollection.UpdateOneAsync(x => x.ReviewId == id, update);
        }

        public async Task SetVisibilityAsync(string id, bool isActive)
        {
            await _reviewCollection.UpdateOneAsync(x => x.ReviewId == id, Builders<Review>.Update.Set(x => x.IsActive, isActive));
        }

        public async Task<double> GetAverageRatingAsync()
        {
            var result = await _reviewCollection.Aggregate()
                .Match(PublishedFilter)
                .Group(x => 1, g => new { Avg = g.Average(r => r.Rating) })
                .FirstOrDefaultAsync();
            return result == null ? 0 : Math.Round(result.Avg, 1);
        }

        public async Task<long> GetPublishedReviewCountAsync() => await _reviewCollection.CountDocumentsAsync(PublishedFilter);

        public async Task<long> GetTotalReviewCountAsync() => await _reviewCollection.CountDocumentsAsync(x => true);

        public async Task<long> GetLast30DaysReviewCountAsync()
        {
            var last30Days = DateTime.UtcNow.AddDays(-30);
            return await _reviewCollection.CountDocumentsAsync(x => x.CreatedDate >= last30Days);
        }

        // AGGREGATION: puan dağılımı ($group by Rating), olumlu oran ve son 30 gün
        public async Task<ReviewStatisticsDto> GetStatisticsAsync()
        {
            var dto = new ReviewStatisticsDto
            {
                TotalCount = await GetTotalReviewCountAsync(),
                ApprovedCount = await _reviewCollection.CountDocumentsAsync(PublishedFilter),
                PendingCount = await _reviewCollection.CountDocumentsAsync(x => x.Status == ReviewStatus.Pending),
                HiddenCount = await _reviewCollection.CountDocumentsAsync(x => x.Status == ReviewStatus.Rejected || !x.IsActive),
                AverageRating = await GetAverageRatingAsync()
            };

            var distribution = await _reviewCollection.Aggregate()
                .Match(PublishedFilter)
                .Group(x => x.Rating, g => new { Rating = g.Key, Count = g.Count() })
                .ToListAsync();
            foreach (var d in distribution.Where(d => d.Rating >= 1 && d.Rating <= 5))
                dto.Distribution[d.Rating - 1] = d.Count;

            var approvedTotal = dto.Distribution.Sum();
            dto.PositiveRatio = approvedTotal == 0 ? 0 : Math.Round((dto.Distribution[3] + dto.Distribution[4]) * 100.0 / approvedTotal, 1);

            var last30 = DateTime.UtcNow.AddDays(-30);
            var recent = await _reviewCollection.Find(x => x.CreatedDate >= last30)
                .Project(x => new { x.Rating, x.Status, x.IsActive })
                .ToListAsync();
            dto.Last30DaysCount = recent.Count;
            var recentPublished = recent.Where(x => x.Status == ReviewStatus.Approved && x.IsActive).ToList();
            dto.Last30DaysAverage = recentPublished.Count == 0 ? 0 : Math.Round(recentPublished.Average(x => x.Rating), 1);
            dto.Last30DaysPositiveRatio = recentPublished.Count == 0 ? 0 : Math.Round(recentPublished.Count(x => x.Rating >= 4) * 100.0 / recentPublished.Count, 1);
            return dto;
        }

        // Konaklama bazlı puan özeti (liste ve detay sayfaları için)
        public async Task<Dictionary<string, (double Average, int Count)>> GetRatingsByHouseAsync()
        {
            var values = await _reviewCollection.Aggregate()
                .Match(PublishedFilter)
                .Group(x => x.HouseId, g => new { HouseId = g.Key, Avg = g.Average(r => r.Rating), Count = g.Count() })
                .ToListAsync();
            return values.Where(x => x.HouseId != null)
                .ToDictionary(x => x.HouseId, x => (Math.Round(x.Avg, 1), x.Count));
        }

        // AI yorum analizi için: kişisel veri İÇERMEZ (isim, e-posta gönderilmez)
        public async Task<List<(int Rating, string Comment)>> GetCommentsForAnalysisAsync(string? houseId, int limit = 60)
        {
            var filter = Builders<Review>.Filter.Ne(x => x.Status, ReviewStatus.Rejected);
            if (!string.IsNullOrWhiteSpace(houseId)) filter &= Builders<Review>.Filter.Eq(x => x.HouseId, houseId);
            var values = await _reviewCollection.Find(filter).SortByDescending(x => x.CreatedDate).Limit(limit)
                .Project(x => new { x.Rating, x.Comment })
                .ToListAsync();
            return values.Select(x => (x.Rating, x.Comment ?? "")).ToList();
        }
    }
}
