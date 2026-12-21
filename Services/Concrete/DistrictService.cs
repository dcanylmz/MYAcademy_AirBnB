using AutoMapper;
using MongoDB.Driver;
using MYAcademy_AirBnB.Data;
using MYAcademy_AirBnB.Dtos.DistrictDtos;
using MYAcademy_AirBnB.Entities;
using MYAcademy_AirBnB.Enums;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Services.Concrete
{
    public class DistrictService : IDistrictService
    {
        private readonly IMongoCollection<District> _districtCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMapper _mapper;

        public DistrictService(MongoContext context, IMapper mapper)
        {
            _districtCollection = context.Districts;
            _houseCollection = context.Houses;
            _reservationCollection = context.Reservations;
            _mapper = mapper;
        }

        public async Task<List<ResultDistrictDto>> GetAllDistrictsAsync()
        {
            var values = await _districtCollection.Find(x => true).SortBy(x => x.DistrictName).ToListAsync();
            return _mapper.Map<List<ResultDistrictDto>>(values);
        }

        // İLİŞKİLİ SORGU + AGGREGATION: bölge bazlı konaklama sayısı, ortalama fiyat ve gelir
        public async Task<List<ResultDistrictDto>> GetAllDistrictsWithStatsAsync()
        {
            var values = await GetAllDistrictsAsync();

            // 1) Houses: bölgeye göre grupla → ev sayısı + ortalama gecelik fiyat ($group)
            var houseStats = await _houseCollection.Aggregate()
                .Group(h => h.DistrictId, g => new
                {
                    DistrictId = g.Key,
                    Count = g.Count(),
                    AveragePrice = g.Average(x => x.PricePerNight)
                })
                .ToListAsync();

            // 2) Reservations: iptaller hariç, eve göre toplam gelir ve rezervasyon sayısı
            var revenueByHouse = await _reservationCollection.Aggregate()
                .Match(r => r.Status != ReservationStatus.Canceled)
                .Group(r => r.HouseId, g => new
                {
                    HouseId = g.Key,
                    Revenue = g.Sum(x => x.TotalPrice),
                    Count = g.Count()
                })
                .ToListAsync();

            // 3) Ev → bölge eşlemesi (sadece gereken iki alan çekilir: projection)
            var houseDistricts = await _houseCollection.Find(x => true)
                .Project(h => new { h.HouseId, h.DistrictId })
                .ToListAsync();
            var districtOfHouse = houseDistricts
                .Where(x => x.HouseId != null)
                .ToDictionary(x => x.HouseId, x => x.DistrictId ?? "");

            var revenueByDistrict = new Dictionary<string, (decimal Revenue, int Count)>();
            foreach (var r in revenueByHouse)
            {
                if (r.HouseId == null || !districtOfHouse.TryGetValue(r.HouseId, out var districtId)) continue;
                revenueByDistrict.TryGetValue(districtId, out var current);
                revenueByDistrict[districtId] = (current.Revenue + r.Revenue, current.Count + r.Count);
            }

            var houseStatDict = houseStats.Where(x => x.DistrictId != null).ToDictionary(x => x.DistrictId);
            foreach (var item in values)
            {
                if (houseStatDict.TryGetValue(item.DistrictId, out var hs))
                {
                    item.HouseCount = hs.Count;
                    item.AveragePrice = Math.Round(hs.AveragePrice, 0);
                }
                if (revenueByDistrict.TryGetValue(item.DistrictId, out var rs))
                {
                    item.Revenue = rs.Revenue;
                    item.ReservationCount = rs.Count;
                }
            }
            return values;
        }

        public async Task<GetByIdDistrictDto> GetByIdDistrictAsync(string id)
        {
            if (!IdHelper.IsValid(id)) return null!;
            var value = await _districtCollection.Find(x => x.DistrictId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdDistrictDto>(value);
        }

        public async Task CreateDistrictAsync(CreateDistrictDto createDistrictDto)
        {
            var value = _mapper.Map<District>(createDistrictDto);
            value.NameTranslations = createDistrictDto.NameTranslations.CleanTranslations();
            value.DescriptionTranslations = createDistrictDto.DescriptionTranslations.CleanTranslations();
            await _districtCollection.InsertOneAsync(value);
        }

        public async Task UpdateDistrictAsync(UpdateDistrictDto updateDistrictDto)
        {
            var value = _mapper.Map<District>(updateDistrictDto);
            value.NameTranslations = updateDistrictDto.NameTranslations.CleanTranslations();
            value.DescriptionTranslations = updateDistrictDto.DescriptionTranslations.CleanTranslations();
            await _districtCollection.ReplaceOneAsync(x => x.DistrictId == updateDistrictDto.DistrictId, value);
        }

        public async Task<long> GetHouseCountAsync(string districtId)
            => await _houseCollection.CountDocumentsAsync(x => x.DistrictId == districtId);

        public async Task DeleteDistrictAsync(string id)
        {
            await _districtCollection.DeleteOneAsync(x => x.DistrictId == id);
        }
    }
}
