using AutoMapper;
using MongoDB.Driver;
using MYAcademy_AirBnB.Data;
using MYAcademy_AirBnB.Dtos.AmenityDtos;
using MYAcademy_AirBnB.Entities;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Services.Concrete
{
    public class AmenityService : IAmenityService
    {
        private readonly IMongoCollection<Amenity> _amenityCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMapper _mapper;

        public AmenityService(MongoContext context, IMapper mapper)
        {
            _amenityCollection = context.Amenities;
            _houseCollection = context.Houses;
            _mapper = mapper;
        }

        public async Task CreateAmenityAsync(CreateAmenityDto createAmenityDto)
        {
            var value = _mapper.Map<Amenity>(createAmenityDto);
            value.NameTranslations = createAmenityDto.NameTranslations.CleanTranslations();
            await _amenityCollection.InsertOneAsync(value);
        }

        // Olanak silinince evlerdeki referansı da kaldırılır ($pull), böylece geçersiz ID kalmaz
        public async Task DeleteAmenityAsync(string id)
        {
            await _amenityCollection.DeleteOneAsync(x => x.AmenityId == id);
            await _houseCollection.UpdateManyAsync(h => h.AmenityIds.Contains(id),
                Builders<House>.Update.Pull(h => h.AmenityIds, id));
        }

        public async Task<long> GetHouseCountAsync(string amenityId)
            => await _houseCollection.CountDocumentsAsync(h => h.AmenityIds.Contains(amenityId));

        public async Task<List<ResultAmenityDto>> GetAllAmenitiesAsync()
        {
            var values = await _amenityCollection.Find(x => true).SortBy(x => x.AmenityName).ToListAsync();
            return _mapper.Map<List<ResultAmenityDto>>(values);
        }

        public async Task<GetByIdAmenityDto> GetByIdAmenityAsync(string id)
        {
            if (!IdHelper.IsValid(id)) return null!;
            var value = await _amenityCollection.Find(x => x.AmenityId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdAmenityDto>(value);
        }

        public async Task UpdateAmenityAsync(UpdateAmenityDto updateAmenityDto)
        {
            var value = _mapper.Map<Amenity>(updateAmenityDto);
            value.NameTranslations = updateAmenityDto.NameTranslations.CleanTranslations();
            await _amenityCollection.ReplaceOneAsync(x => x.AmenityId == updateAmenityDto.AmenityId, value);
        }
    }
}
