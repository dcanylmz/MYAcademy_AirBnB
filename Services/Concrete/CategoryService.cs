using AutoMapper;
using MongoDB.Driver;
using MYAcademy_AirBnB.Data;
using MYAcademy_AirBnB.Dtos.CategoryDtos;
using MYAcademy_AirBnB.Entities;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Services.Concrete
{
    public class CategoryService : ICategoryService
    {
        private readonly IMongoCollection<Category> _categoryCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMapper _mapper;

        public CategoryService(MongoContext context, IMapper mapper)
        {
            _categoryCollection = context.Categories;
            _houseCollection = context.Houses;
            _mapper = mapper;
        }

        public async Task CreateCategoryAsync(CreateCategoryDto createCategoryDto)
        {
            var category = _mapper.Map<Category>(createCategoryDto);
            category.NameTranslations = createCategoryDto.NameTranslations.CleanTranslations();
            category.DescriptionTranslations = createCategoryDto.DescriptionTranslations.CleanTranslations();
            await _categoryCollection.InsertOneAsync(category);
        }

        public async Task DeleteCategoryAsync(string id)
        {
            await _categoryCollection.DeleteOneAsync(x => x.CategoryId == id);
        }

        public async Task<List<ResultCategoryDto>> GetAllCategoriesAsync()
        {
            var values = await _categoryCollection.Find(x => true).SortBy(x => x.CategoryName).ToListAsync();
            return _mapper.Map<List<ResultCategoryDto>>(values);
        }

        public async Task<GetByIdCategoryDto> GetCategoryByIdAsync(string id)
        {
            if (!IdHelper.IsValid(id)) return null!;
            var value = await _categoryCollection.Find(x => x.CategoryId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdCategoryDto>(value);
        }

        public async Task UpdateCategoryAsync(UpdateCategoryDto updateCategoryDto)
        {
            var value = _mapper.Map<Category>(updateCategoryDto);
            value.NameTranslations = updateCategoryDto.NameTranslations.CleanTranslations();
            value.DescriptionTranslations = updateCategoryDto.DescriptionTranslations.CleanTranslations();
            await _categoryCollection.ReplaceOneAsync(x => x.CategoryId == updateCategoryDto.CategoryId, value);
        }

        public async Task<long> GetHouseCountAsync(string categoryId)
            => await _houseCollection.CountDocumentsAsync(x => x.CategoryId == categoryId);
    }
}
