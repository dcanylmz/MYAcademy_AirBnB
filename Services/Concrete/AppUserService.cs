using AutoMapper;
using MongoDB.Driver;
using MYAcademy_AirBnB.Data;
using MYAcademy_AirBnB.Dtos.AppUserDtos;
using MYAcademy_AirBnB.Entities;
using MYAcademy_AirBnB.Enums;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Services.Concrete
{
    public class AppUserService : IAppUserService
    {
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMapper _mapper;

        public AppUserService(MongoContext context, IMapper mapper)
        {
            _appUserCollection = context.AppUsers;
            _reservationCollection = context.Reservations;
            _mapper = mapper;
        }

        public async Task CreateAppUserAsync(CreateAppUserDto createAppUserDto)
        {
            var value = _mapper.Map<AppUser>(createAppUserDto);
            value.Email = value.Email.Trim().ToLowerInvariant();
            await _appUserCollection.InsertOneAsync(value);
        }

        public async Task DeleteAppUserAsync(string id)
        {
            await _appUserCollection.DeleteOneAsync(x => x.AppUserId == id);
        }

        public async Task<List<ResultAppUserDto>> GetAllAppUsersAsync()
        {
            var values = await _appUserCollection.Find(x => true).SortByDescending(x => x.CreatedDate).ToListAsync();
            return _mapper.Map<List<ResultAppUserDto>>(values);
        }

        // İLİŞKİLİ SORGU + AGGREGATION: Müşteri → Rezervasyonlar
        // Rezervasyon sayısı, toplam harcama, son konaklama ve dinamik VIP segmenti hesaplanır.
        // İptal edilen rezervasyonlar harcamaya dahil edilmez.
        public async Task<List<ResultAppUserDto>> GetAllAppUsersWithStatsAsync()
        {
            var values = await GetAllAppUsersAsync();
            var today = DateTime.UtcNow.Date;

            var stats = await _reservationCollection.Aggregate()
                .Match(r => r.Status != ReservationStatus.Canceled)
                .Group(r => r.AppUserId, g => new
                {
                    AppUserId = g.Key,
                    Count = g.Count(),
                    Total = g.Sum(x => x.TotalPrice),
                    LastCheckOut = g.Max(x => x.CheckOutDate)
                })
                .ToListAsync();

            // "Son konaklama": bugüne kadar çıkışı yapılmış en son rezervasyon
            var lastStays = await _reservationCollection.Aggregate()
                .Match(r => r.Status != ReservationStatus.Canceled && r.CheckOutDate <= today)
                .Group(r => r.AppUserId, g => new { AppUserId = g.Key, Last = g.Max(x => x.CheckOutDate) })
                .ToListAsync();

            var statDict = stats.Where(x => x.AppUserId != null).ToDictionary(x => x.AppUserId);
            var lastDict = lastStays.Where(x => x.AppUserId != null).ToDictionary(x => x.AppUserId, x => x.Last);

            foreach (var item in values)
            {
                if (statDict.TryGetValue(item.AppUserId, out var s))
                {
                    item.ReservationCount = s.Count;
                    item.TotalSpent = s.Total;
                }
                if (lastDict.TryGetValue(item.AppUserId, out var last))
                    item.LastStayDate = last;

                item.Segment = CustomerSegmentRules.Calculate(item.ReservationCount, item.TotalSpent);
            }
            return values;
        }

        public async Task<GetByIdAppUserDto> GetByIdAppUserAsync(string id)
        {
            if (!IdHelper.IsValid(id)) return null!;
            var value = await _appUserCollection.Find(x => x.AppUserId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdAppUserDto>(value);
        }

        public async Task UpdateAppUserAsync(UpdateAppUserDto updateAppUserDto)
        {
            var value = _mapper.Map<AppUser>(updateAppUserDto);
            value.Email = value.Email.Trim().ToLowerInvariant();
            await _appUserCollection.ReplaceOneAsync(x => x.AppUserId == updateAppUserDto.AppUserId, value);
        }

        public async Task<bool> EmailExistsAsync(string email, string? exceptId = null)
        {
            var normalized = (email ?? "").Trim().ToLowerInvariant();
            return await _appUserCollection.Find(x => x.Email == normalized && x.AppUserId != exceptId).AnyAsync();
        }
    }
}
