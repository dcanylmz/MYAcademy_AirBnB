using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirBnB.Controllers.Base;
using MYAcademy_AirBnB.Dtos.CategoryDtos;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Controllers
{
    public class CategoryController : AdminControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly IMapper _mapper;

        public CategoryController(ICategoryService categoryService, IMapper mapper, IStringLocalizer<SharedResource> localizer)
            : base(localizer)
        {
            _categoryService = categoryService;
            _mapper = mapper;
        }

        public async Task<IActionResult> CategoryList()
        {
            var values = await _categoryService.GetAllCategoriesAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateCategory()
        {
            return View(new CreateCategoryDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory(CreateCategoryDto createCategoryDto)
        {
            if (!ModelState.IsValid) return View(createCategoryDto);
            await _categoryService.CreateCategoryAsync(createCategoryDto);
            Notify(L["Kategori eklendi."]);
            return RedirectToAction("CategoryList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateCategory(string id)
        {
            var value = await _categoryService.GetCategoryByIdAsync(id);
            if (value == null) return RedirectToAction("CategoryList");
            return View(value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryDto updateCategoryDto)
        {
            if (!ModelState.IsValid) return View(_mapper.Map<GetByIdCategoryDto>(updateCategoryDto));
            await _categoryService.UpdateCategoryAsync(updateCategoryDto);
            Notify(L["Kategori güncellendi."]);
            return RedirectToAction("CategoryList");
        }

        // Konaklamalarda kullanılan kategori silinmez (geçersiz referans oluşmasın); pasif yapılması önerilir.
        public async Task<IActionResult> DeleteCategory(string id)
        {
            var count = await _categoryService.GetHouseCountAsync(id);
            if (count > 0)
            {
                Notify(L["Bu kategori {0} konaklamada kullanılıyor. Silmek yerine pasif yapabilirsiniz.", count], "error");
                return RedirectToAction("CategoryList");
            }
            await _categoryService.DeleteCategoryAsync(id);
            Notify(L["Kategori silindi."]);
            return RedirectToAction("CategoryList");
        }
    }
}
