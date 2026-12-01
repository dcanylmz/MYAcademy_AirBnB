using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirBnB.Dtos.CategoryDtos;
using MYAcademy_AirBnB.Dtos.CityDtos;
using MYAcademy_AirBnB.Entities;
using MYAcademy_AirBnB.Services.Abstract;
using MYAcademy_AirBnB.Settings;

namespace MYAcademy_AirBnB.Services.Concrete
{
    public class CityService : ICityService
    {
        private readonly IMongoCollection<City> _cityCollection;
        private readonly IMapper _mapper;

        public CityService(IMapper mapper, IOptions<MongoDBSettings> mongoDbSettings)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var MongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _cityCollection = MongoDatabase.GetCollection<City>(mongoDbSettings.Value.CityCollectionName);
            _mapper = mapper;
        }

        public async Task CreateCityAsync(CreateCityDto createCityDto)
        {
            var value = _mapper.Map<City>(createCityDto);
            await _cityCollection.InsertOneAsync(value);
        }

        public async Task DeleteCityAsync(string id)
        {
            await _cityCollection.DeleteOneAsync(x=>x.CityId == id);
        }

        public async Task<List<ResultCityDto>> GetAllCitiesAsync()
        {
            var values = await _cityCollection.Find(x=>true).ToListAsync();
            return _mapper.Map<List<ResultCityDto>>(values);
        }

        public async Task<GetByIdCityDto> GetByIdCityAsync(string id)
        {
            var value = await _cityCollection.Find(x => x.CityId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdCityDto>(value);
        }

        public async Task UpdateCityAsync(UpdateCityDto updateCityDto)
        {
            var value = _mapper.Map<City>(updateCityDto);
            await _cityCollection.ReplaceOneAsync(x => x.CityId == updateCityDto.CityId, value);
        }
    }
}
