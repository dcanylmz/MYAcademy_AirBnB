using AutoMapper;
using MongoDB.Driver;
using MYAcademy_AirBnB.Data;
using MYAcademy_AirBnB.Dtos.AmenityDtos;
using MYAcademy_AirBnB.Dtos.CategoryDtos;
using MYAcademy_AirBnB.Dtos.Common;
using MYAcademy_AirBnB.Dtos.DistrictDtos;
using MYAcademy_AirBnB.Dtos.HouseDtos;
using MYAcademy_AirBnB.Dtos.ReservationDtos;
using MYAcademy_AirBnB.Dtos.StayDtos;
using MYAcademy_AirBnB.Entities;
using MYAcademy_AirBnB.Enums;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Services.Concrete
{
    // Ziyaretçi arayüzünün (ana sayfa, listeleme, detay) sorguları.
    // Yalnızca yayındaki (IsActive) kayıtlar gösterilir; metinler seçili dile göre çevrilir.
    public class StayService : IStayService
    {
        public const int PageSize = 9;

        private readonly MongoContext _context;
        private readonly IHouseService _houseService;
        private readonly IReviewService _reviewService;
        private readonly IReservationService _reservationService;
        private readonly IDistrictService _districtService;
        private readonly IMapper _mapper;

        public StayService(MongoContext context, IHouseService houseService, IReviewService reviewService,
            IReservationService reservationService, IDistrictService districtService, IMapper mapper)
        {
            _context = context;
            _houseService = houseService;
            _reviewService = reviewService;
            _reservationService = reservationService;
            _districtService = districtService;
            _mapper = mapper;
        }

        // ------------------------------------------------------------------
        // Ana sayfa
        // ------------------------------------------------------------------
        public async Task<HomePageDto> GetHomeAsync()
        {
            var dto = new HomePageDto();

            var districts = (await _districtService.GetAllDistrictsWithStatsAsync()).Where(x => x.IsActive).ToList();
            // Popüler bölgeler: vitrine alınanlar önce, sonra en çok rezervasyon alanlar
            dto.Districts = districts
                .OrderByDescending(x => x.IsShowcase)
                .ThenByDescending(x => x.ReservationCount)
                .Take(8)
                .Select(LocalizeDistrict)
                .ToList();
            dto.DistrictCount = districts.Count;

            dto.Categories = (await GetActiveCategoriesAsync()).ToList();
            var categoryCounts = await _context.Houses.Aggregate()
                .Match(h => h.IsActive)
                .Group(h => h.CategoryId, g => new { CategoryId = g.Key, Count = g.Count() })
                .ToListAsync();
            dto.CategoryHouseCounts = categoryCounts.Where(x => x.CategoryId != null).ToDictionary(x => x.CategoryId, x => x.Count);

            var featured = await _context.Houses.Find(h => h.IsActive && h.IsFeatured).Limit(8).ToListAsync();
            if (featured.Count < 4)
            {
                // Öne çıkan az ise en yeni konaklamalarla tamamla
                var ids = featured.Select(x => x.HouseId).ToList();
                featured.AddRange(await _context.Houses.Find(h => h.IsActive && !ids.Contains(h.HouseId))
                    .SortByDescending(h => h.CreatedDate).Limit(8 - featured.Count).ToListAsync());
            }
            dto.FeaturedHouses = await _houseService.EnrichAsync(featured);

            dto.Reviews = (await _reviewService.GetPublishedReviewsAsync(limit: 12))
                .Where(x => x.Rating >= 4)
                .Take(6)
                .ToList();
            dto.HouseCount = await _context.Houses.CountDocumentsAsync(h => h.IsActive);
            dto.AverageRating = await _reviewService.GetAverageRatingAsync();
            dto.ReviewCount = await _reviewService.GetPublishedReviewCountAsync();
            return dto;
        }

        // ------------------------------------------------------------------
        // Listeleme: bölge, kategori, fiyat, kapasite, tarih, puan, olanak filtreleri
        // ------------------------------------------------------------------
        public async Task<StaySearchResultDto> SearchAsync(StayFilterDto filter)
        {
            var fb = Builders<House>.Filter;
            var query = fb.Eq(h => h.IsActive, true);

            if (IdHelper.IsValid(filter.DistrictId)) query &= fb.Eq(h => h.DistrictId, filter.DistrictId);
            if (IdHelper.IsValid(filter.CategoryId)) query &= fb.Eq(h => h.CategoryId, filter.CategoryId);
            if (filter.MinPrice is > 0) query &= fb.Gte(h => h.PricePerNight, filter.MinPrice.Value);
            if (filter.MaxPrice is > 0) query &= fb.Lte(h => h.PricePerNight, filter.MaxPrice.Value);
            if (filter.Guests is > 0) query &= fb.Gte(h => h.GuestCapacity, filter.Guests.Value);

            var amenityIds = IdHelper.ValidDistinct(filter.AmenityIds ?? new());
            if (amenityIds.Count > 0) query &= fb.All(h => h.AmenityIds, amenityIds);   // seçilen olanakların HEPSİ olmalı

            // Tarih filtresi: o tarihlerde aktif (iptal edilmemiş) rezervasyonu olan evler çıkarılır
            if (filter.HasDates)
            {
                var checkIn = ReservationService.ToDay(filter.CheckIn!.Value);
                var checkOut = ReservationService.ToDay(filter.CheckOut!.Value);
                var busyHouseIds = await _context.Reservations
                    .Distinct(r => r.HouseId,
                        Builders<Reservation>.Filter.Where(r => r.Status != ReservationStatus.Canceled && r.CheckInDate < checkOut && r.CheckOutDate > checkIn))
                    .ToListAsync();
                var validBusy = IdHelper.ValidDistinct(busyHouseIds);
                if (validBusy.Count > 0) query &= fb.Nin(h => h.HouseId, validBusy);
            }

            var houses = await _context.Houses.Find(query).ToListAsync();
            var items = await _houseService.EnrichAsync(houses);

            if (filter.MinRating is > 0) items = items.Where(x => x.AverageRating >= filter.MinRating.Value).ToList();

            items = filter.Sort switch
            {
                "price_asc" => items.OrderBy(x => x.PricePerNight).ToList(),
                "price_desc" => items.OrderByDescending(x => x.PricePerNight).ToList(),
                "rating" => items.OrderByDescending(x => x.AverageRating).ThenByDescending(x => x.ReviewCount).ToList(),
                "newest" => items.OrderByDescending(x => x.CreatedDate).ToList(),
                _ => items.OrderByDescending(x => x.IsFeatured).ThenByDescending(x => x.AverageRating).ToList()
            };

            var result = new StaySearchResultDto
            {
                Filter = filter,
                TotalCount = items.Count,
                PageCount = Math.Max(1, (int)Math.Ceiling(items.Count / (double)PageSize)),
                Districts = (await _districtService.GetAllDistrictsWithStatsAsync()).Where(x => x.IsActive).Select(LocalizeDistrict).OrderBy(x => x.DistrictName).ToList(),
                Categories = await GetActiveCategoriesAsync(),
                Amenities = await GetActiveAmenitiesAsync()
            };
            result.Page = Math.Clamp(filter.Page, 1, result.PageCount);
            result.Items = items.Skip((result.Page - 1) * PageSize).Take(PageSize).ToList();

            var maxPrice = await _context.Houses.Find(h => h.IsActive).SortByDescending(h => h.PricePerNight).Limit(1)
                .Project(h => h.PricePerNight).FirstOrDefaultAsync();
            result.MaxPriceInCatalog = maxPrice;
            return result;
        }

        // ------------------------------------------------------------------
        // Detay
        // ------------------------------------------------------------------
        public async Task<StayDetailDto?> GetDetailAsync(string houseId)
        {
            if (!IdHelper.IsValid(houseId)) return null;
            var house = await _context.Houses.Find(h => h.HouseId == houseId && h.IsActive).FirstOrDefaultAsync();
            if (house == null) return null;

            var dto = new StayDetailDto
            {
                House = (await _houseService.EnrichAsync(new List<House> { house })).First()
            };

            if (IdHelper.IsValid(house.DistrictId))
            {
                var district = await _context.Districts.Find(d => d.DistrictId == house.DistrictId).FirstOrDefaultAsync();
                if (district != null) dto.District = LocalizeDistrict(_mapper.Map<ResultDistrictDto>(district));
            }
            if (IdHelper.IsValid(house.CategoryId))
            {
                var category = await _context.Categories.Find(c => c.CategoryId == house.CategoryId).FirstOrDefaultAsync();
                if (category != null) dto.Category = LocalizeCategory(_mapper.Map<ResultCategoryDto>(category));
            }

            var amenityIds = IdHelper.ValidDistinct(house.AmenityIds ?? new());
            var amenities = await _context.Amenities.Find(a => amenityIds.Contains(a.AmenityId)).ToListAsync();
            dto.Amenities = amenities.Select(a => LocalizeAmenity(_mapper.Map<ResultAmenityDto>(a))).ToList();

            dto.Gallery = new List<string?> { house.ImageUrl }
                .Concat(house.Images ?? new())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x!)
                .Distinct()
                .ToList();

            dto.Reviews = await _reviewService.GetPublishedReviewsAsync(houseId);
            foreach (var r in dto.Reviews.Where(r => r.Rating is >= 1 and <= 5))
                dto.RatingDistribution[r.Rating - 1]++;

            // Benzer konaklamalar: aynı bölge veya kategori, fiyatı yakın olanlar önce
            var similar = await _context.Houses
                .Find(h => h.IsActive && h.HouseId != houseId && (h.DistrictId == house.DistrictId || h.CategoryId == house.CategoryId))
                .ToListAsync();
            var ordered = similar
                .OrderByDescending(h => h.DistrictId == house.DistrictId && h.CategoryId == house.CategoryId)
                .ThenBy(h => Math.Abs(h.PricePerNight - house.PricePerNight))
                .Take(4)
                .ToList();
            dto.Similar = await _houseService.EnrichAsync(ordered);

            dto.BookedRanges = await _reservationService.GetBookedRangesAsync(houseId);
            return dto;
        }

        // ------------------------------------------------------------------
        // Üyeliksiz rezervasyon talebi → "Beklemede" rezervasyon oluşturur
        // ------------------------------------------------------------------
        public async Task<OperationResult> CreateRequestAsync(ReservationRequestDto dto)
        {
            // Önce tarih/kapasite/çakışma kontrolü: geçersiz talepte boşuna müşteri kaydı oluşmasın
            var quote = await _reservationService.GetQuoteAsync(dto.HouseId, dto.CheckIn, dto.CheckOut, dto.Guests);
            if (!quote.IsValid) return OperationResult.Fail(quote.Errors.ToArray());
            if (!quote.IsAvailable) return OperationResult.Fail(quote.Errors.Count > 0 ? quote.Errors.ToArray() : new[] { "Seçtiğiniz tarihler dolu." });

            var email = dto.Email.Trim().ToLowerInvariant();
            var user = await _context.AppUsers.Find(u => u.Email == email).FirstOrDefaultAsync();
            if (user == null)
            {
                user = new AppUser
                {
                    FirstName = dto.FirstName.Trim(),
                    LastName = dto.LastName.Trim(),
                    Email = email,
                    PhoneNumber = dto.PhoneNumber?.Trim() ?? "",
                    Country = dto.Country?.Trim() ?? "",
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                };
                await _context.AppUsers.InsertOneAsync(user);
            }

            return await _reservationService.CreateAsync(new CreateReservationDto
            {
                HouseId = dto.HouseId,
                AppUserId = user.AppUserId,
                CheckInDate = dto.CheckIn,
                CheckOutDate = dto.CheckOut,
                GuestCount = dto.Guests,
                Status = ReservationStatus.Pending,
                PaymentStatus = PaymentStatus.Unpaid
            }, allowInactiveHouse: false);
        }

        // ------------------------------------------------------------------
        // Yardımcılar: seçili dile çeviri
        // ------------------------------------------------------------------
        public async Task<List<ResultCategoryDto>> GetActiveCategoriesAsync()
        {
            var categories = await _context.Categories.Find(c => c.IsActive).SortBy(c => c.CategoryName).ToListAsync();
            return categories.Select(c => LocalizeCategory(_mapper.Map<ResultCategoryDto>(c))).ToList();
        }

        public async Task<List<ResultAmenityDto>> GetActiveAmenitiesAsync()
        {
            var amenities = await _context.Amenities.Find(a => a.IsActive).SortBy(a => a.AmenityName).ToListAsync();
            return amenities.Select(a => LocalizeAmenity(_mapper.Map<ResultAmenityDto>(a))).ToList();
        }

        private static ResultDistrictDto LocalizeDistrict(ResultDistrictDto d)
        {
            d.DistrictName = d.NameTranslations.Localize(d.DistrictName);
            d.Description = d.DescriptionTranslations.Localize(d.Description);
            return d;
        }

        private static ResultCategoryDto LocalizeCategory(ResultCategoryDto c)
        {
            c.CategoryName = c.NameTranslations.Localize(c.CategoryName);
            c.Description = c.DescriptionTranslations.Localize(c.Description);
            return c;
        }

        private static ResultAmenityDto LocalizeAmenity(ResultAmenityDto a)
        {
            a.AmenityName = a.NameTranslations.Localize(a.AmenityName);
            return a;
        }
    }
}
