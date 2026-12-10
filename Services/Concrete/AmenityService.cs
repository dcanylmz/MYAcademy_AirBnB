using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirBnB.Dtos.AmenityDtos;
using MYAcademy_AirBnB.Dtos.AppUserDtos;
using MYAcademy_AirBnB.Entities;
using MYAcademy_AirBnB.Services.Abstract;
using MYAcademy_AirBnB.Settings;

namespace MYAcademy_AirBnB.Services.Concrete
{
    public class AmenityService : IAmenityService
    {
        private readonly IMongoCollection<Amenity> _amenityCollection;
        private readonly IMapper _mapper;

        public AmenityService(IOptions<MongoDBSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var MongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _amenityCollection = MongoDatabase.GetCollection<Amenity>(mongoDbSettings.Value.AmenityCollectionName);
            _mapper = mapper;
        }


        public async Task CreateAmenityAsync(CreateAmenityDto createAmenityDto)
        {
            var value = _mapper.Map<Amenity>(createAmenityDto);
            await _amenityCollection.InsertOneAsync(value);
        }

        public async Task DeleteAmenityAsync(string id)
        {
            await _amenityCollection.DeleteOneAsync(x => x.AmenityId == id);
        }
        public async Task<List<ResultAmenityDto>> GetAllAmenitiesAsync()
        {
            var values = await _amenityCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultAmenityDto>>(values);
        }

        public async Task<GetByIdAmenityDto> GetByIdAmenityAsync(string id)
        {
            var value = await _amenityCollection.Find(x => x.AmenityId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdAmenityDto>(value);
        }

        public async Task UpdateAmenityAsync(UpdateAmenityDto updateAmenityDto)
        {
            var value = _mapper.Map<Amenity>(updateAmenityDto);
            await _amenityCollection.ReplaceOneAsync(x => x.AmenityId == updateAmenityDto.AmenityId, value);
        }
    }
}
