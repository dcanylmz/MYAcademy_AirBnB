using AutoMapper;
using MongoDB.Driver;
using MYAcademy_AirBnB.Data;
using MYAcademy_AirBnB.Dtos.HouseDtos;
using MYAcademy_AirBnB.Entities;
using MYAcademy_AirBnB.Enums;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Services.Concrete
{
    public class HouseService : IHouseService
    {
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<Category> _categoryCollection;
        private readonly IMongoCollection<District> _districtCollection;
        private readonly IMongoCollection<Amenity> _amenityCollection;
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IReviewService _reviewService;
        private readonly IMapper _mapper;

        public HouseService(MongoContext context, IReviewService reviewService, IMapper mapper)
        {
            _houseCollection = context.Houses;
            _categoryCollection = context.Categories;
            _districtCollection = context.Districts;
            _amenityCollection = context.Amenities;
            _reservationCollection = context.Reservations;
            _reviewService = reviewService;
            _mapper = mapper;
        }

        public async Task<List<ResultHouseDto>> GetAllHousesAsync()
        {
            var values = await _houseCollection.Find(x => true).SortByDescending(x => x.CreatedDate).ToListAsync();
            return _mapper.Map<List<ResultHouseDto>>(values);
        }

        // İLİŞKİLİ SORGU: House → Category, District, Amenities (+ puan ve rezervasyon sayısı)
        // ID'ler toplanır, her collection TEK sorguda çekilir, sözlükle eşleştirilir.
        public async Task<List<ResultHouseDto>> GetAllHousesWithDetailsAsync()
        {
            var houses = await _houseCollection.Find(x => true).SortByDescending(x => x.CreatedDate).ToListAsync();
            return await EnrichAsync(houses);
        }

        public async Task<List<ResultHouseDto>> EnrichAsync(List<House> houses)
        {
            var categoryIds = IdHelper.ValidDistinct(houses.Select(x => x.CategoryId));
            var districtIds = IdHelper.ValidDistinct(houses.Select(x => x.DistrictId));
            var amenityIds = IdHelper.ValidDistinct(houses.SelectMany(x => x.AmenityIds ?? new()));

            var categories = await _categoryCollection.Find(x => categoryIds.Contains(x.CategoryId)).ToListAsync();
            var districts = await _districtCollection.Find(x => districtIds.Contains(x.DistrictId)).ToListAsync();
            var amenities = await _amenityCollection.Find(x => amenityIds.Contains(x.AmenityId)).ToListAsync();

            var categoryNames = categories.ToDictionary(x => x.CategoryId, x => x.NameTranslations.Localize(x.CategoryName));
            var districtNames = districts.ToDictionary(x => x.DistrictId, x => x.NameTranslations.Localize(x.DistrictName));
            var amenityNames = amenities.ToDictionary(x => x.AmenityId, x => x.NameTranslations.Localize(x.AmenityName));

            var ratings = await _reviewService.GetRatingsByHouseAsync();
            var reservationCounts = (await _reservationCollection.Aggregate()
                    .Match(r => r.Status != ReservationStatus.Canceled)
                    .Group(r => r.HouseId, g => new { HouseId = g.Key, Count = g.Count() })
                    .ToListAsync())
                .Where(x => x.HouseId != null)
                .ToDictionary(x => x.HouseId, x => x.Count);

            var values = _mapper.Map<List<ResultHouseDto>>(houses);
            for (int i = 0; i < values.Count; i++)
            {
                var item = values[i];
                var house = houses[i];
                item.Title = house.TitleTranslations.Localize(house.Title);
                item.Description = house.DescriptionTranslations.Localize(house.Description);
                item.CategoryName = categoryNames.GetValueOrDefault(item.CategoryId ?? "", "Bilinmeyen kategori");
                item.DistrictName = districtNames.GetValueOrDefault(item.DistrictId ?? "", "Bilinmeyen bölge");
                item.AmenityNames = (item.AmenityIds ?? new())
                    .Where(amenityNames.ContainsKey)
                    .Select(id => amenityNames[id])
                    .ToList();
                if (ratings.TryGetValue(item.HouseId, out var r))
                {
                    item.AverageRating = r.Average;
                    item.ReviewCount = r.Count;
                }
                item.ReservationCount = reservationCounts.GetValueOrDefault(item.HouseId);
            }
            return values;
        }

        public async Task<GetByIdHouseDto> GetByIdHouseAsync(string id)
        {
            if (!IdHelper.IsValid(id)) return null!;
            var value = await _houseCollection.Find(x => x.HouseId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdHouseDto>(value);
        }

        public async Task CreateHouseAsync(CreateHouseDto createHouseDto)
        {
            // Önce DTO temizlenir, SONRA mapping yapılır (mapping o anki değerleri kopyalar)
            createHouseDto.Images = CleanImages(createHouseDto.Images);
            createHouseDto.AmenityIds = IdHelper.ValidDistinct(createHouseDto.AmenityIds ?? new());
            var house = _mapper.Map<House>(createHouseDto);
            house.TitleTranslations = createHouseDto.TitleTranslations.CleanTranslations();
            house.DescriptionTranslations = createHouseDto.DescriptionTranslations.CleanTranslations();
            house.CreatedDate = DateTime.UtcNow;
            await _houseCollection.InsertOneAsync(house);
        }

        public async Task UpdateHouseAsync(UpdateHouseDto updateHouseDto)
        {
            updateHouseDto.Images = CleanImages(updateHouseDto.Images);
            updateHouseDto.AmenityIds = IdHelper.ValidDistinct(updateHouseDto.AmenityIds ?? new());
            var value = _mapper.Map<House>(updateHouseDto);
            value.TitleTranslations = updateHouseDto.TitleTranslations.CleanTranslations();
            value.DescriptionTranslations = updateHouseDto.DescriptionTranslations.CleanTranslations();
            if (value.CreatedDate == default) value.CreatedDate = DateTime.UtcNow;
            await _houseCollection.ReplaceOneAsync(x => x.HouseId == updateHouseDto.HouseId, value);
        }

        // Rezervasyonu olan bir ev SİLİNMEZ, yayından kaldırılır:
        // aksi halde geçmiş rezervasyonlar, gelir raporları ve yorumlar sahipsiz kalır.
        // Dönüş: true → kalıcı silindi, false → yayından kaldırıldı
        public async Task<bool> DeleteHouseAsync(string id)
        {
            var hasReservations = await _reservationCollection.Find(x => x.HouseId == id).AnyAsync();
            if (hasReservations)
            {
                await _houseCollection.UpdateOneAsync(x => x.HouseId == id,
                    Builders<House>.Update.Set(x => x.IsActive, false).Set(x => x.IsFeatured, false));
                return false;
            }
            await _houseCollection.DeleteOneAsync(x => x.HouseId == id);
            return true;
        }

        public async Task SetPublishedAsync(string id, bool isActive)
            => await _houseCollection.UpdateOneAsync(x => x.HouseId == id, Builders<House>.Update.Set(x => x.IsActive, isActive));

        public async Task SetFeaturedAsync(string id, bool isFeatured)
            => await _houseCollection.UpdateOneAsync(x => x.HouseId == id, Builders<House>.Update.Set(x => x.IsFeatured, isFeatured));

        private static List<string> CleanImages(List<string>? images)
            => images?.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).Distinct().ToList() ?? new();
    }
}
