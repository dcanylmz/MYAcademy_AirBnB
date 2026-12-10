using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirBnB.Dtos.DistrictDtos;
using MYAcademy_AirBnB.Entities;
using MYAcademy_AirBnB.Services.Abstract;
using MYAcademy_AirBnB.Settings;

namespace MYAcademy_AirBnB.Services.Concrete
{
    public class DistrictService : IDistrictService
    {
        private readonly IMongoCollection<District> _districtCollection;
        private readonly IMapper _mapper;

        public DistrictService(IOptions<MongoDBSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _districtCollection = mongoDatabase.GetCollection<District>(mongoDbSettings.Value.DistrictCollectionName);
            _mapper = mapper;
        }

        public async Task CreateDistrictAsync(CreateDistrictDto createDistrictDto)
        {
            var districts = _mapper.Map<District>(createDistrictDto);
            await _districtCollection.InsertOneAsync(districts);
        }

        public async Task DeleteDistrictAsync(string id)
        {
            await _districtCollection.DeleteOneAsync(x => x.DistrictId == id);
        }

        public async Task<List<ResultDistrictDto>> GetAllDistrictsAsync()
        {
            var values = await _districtCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultDistrictDto>>(values);
        }

        public async Task<GetByIdDistrictDto> GetByIdDistrictAsync(string id)
        {
            var value = await _districtCollection.Find(x => x.DistrictId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdDistrictDto>(value);
        }

        public async Task UpdateDistrictAsync(UpdateDistrictDto updateDistrictDto)
        {
            var value = _mapper.Map<District>(updateDistrictDto);
            await _districtCollection.ReplaceOneAsync(x => x.DistrictId == updateDistrictDto.DistrictId, value);
        }
    }
}
