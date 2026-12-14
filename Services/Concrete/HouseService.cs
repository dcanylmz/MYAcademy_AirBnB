using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirBnB.Dtos.HouseDtos;
using MYAcademy_AirBnB.Entities;
using MYAcademy_AirBnB.Services.Abstract;
using MYAcademy_AirBnB.Settings;

namespace MYAcademy_AirBnB.Services.Concrete
{
    public class HouseService : IHouseService
    {
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<Category> _categoryCollection;
        private readonly IMongoCollection<District> _districtCollection;
        private readonly IMapper _mapper;


        public HouseService(IOptions<MongoDBSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _houseCollection = mongoDatabase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);
            _categoryCollection = mongoDatabase.GetCollection<Category>(mongoDbSettings.Value.CategoryCollectionName);
            _districtCollection = mongoDatabase.GetCollection<District>(mongoDbSettings.Value.DistrictCollectionName);
            _mapper = mapper;
        }

        public async Task<List<ResultHouseDto>> GetAllHousesWithDetailsAsync()
        {
            var houses = await _houseCollection.Find(x => true).ToListAsync();

            // Evlerdeki kategori ID'lerini topla. Geçersiz olanları (ör. "1") ele.
            var categoryIds = houses
                .Select(x => x.CategoryId)
                .Where(id => ObjectId.TryParse(id, out _))
                .Distinct()
                .ToList();
            var districtIds = houses
                .Select(x => x.DistrictId)
                .Where(id => ObjectId.TryParse(id, out _))
                .Distinct()
                .ToList();
            var categories = await _categoryCollection
                .Find(x => categoryIds.Contains(x.CategoryId))
                .ToListAsync();

            var districts = await _districtCollection
                .Find(x => districtIds.Contains(x.DistrictId))
                .ToListAsync();

            // ID → ad sözlüğü
            var categoryNames = categories.ToDictionary(x => x.CategoryId, x => x.CategoryName);
            var districtNames = districts.ToDictionary(x => x.DistrictId, x => x.DistrictName);


            var values = _mapper.Map<List<ResultHouseDto>>(houses);
            foreach (var item in values)
            {
                item.CategoryName = categoryNames.GetValueOrDefault(item.CategoryId ?? "", "Bilinmeyen kategori");
                item.DistrictName = districtNames.GetValueOrDefault(item.DistrictId ?? "", "Bilinmeyen bolge");

            }
            return values;
        }

        public async Task CreateHouseAsync(CreateHouseDto createHouseDto)
        {
            createHouseDto.Images = createHouseDto.Images?
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList() ?? new();
            var houses = _mapper.Map<House>(createHouseDto);

            await _houseCollection.InsertOneAsync(houses);
        }

        public async Task DeleteHouseAsync(string id)
        {
            await _houseCollection.DeleteOneAsync(x => x.HouseId == id);
        }

        public async Task<List<ResultHouseDto>> GetAllHousesAsync()
        {
            var values = await _houseCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultHouseDto>>(values);
        }

        public async Task<GetByIdHouseDto> GetByIdHouseAsync(string id)
        {
            var value = await _houseCollection.Find(x => x.HouseId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdHouseDto>(value);

        }

        public async Task UpdateHouseAsync(UpdateHouseDto updateHouseDto)
        {
            var value = _mapper.Map<House>(updateHouseDto);
            await _houseCollection.ReplaceOneAsync(x => x.HouseId == updateHouseDto.HouseId, value);
        }
    }
}
