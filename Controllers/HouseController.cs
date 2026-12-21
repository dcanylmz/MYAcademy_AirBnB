using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using MYAcademy_AirBnB.Controllers.Base;
using MYAcademy_AirBnB.Dtos.HouseDtos;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Controllers
{
    public class HouseController : AdminControllerBase
    {
        private readonly IHouseService _houseService;
        private readonly ICategoryService _categoryService;
        private readonly IDistrictService _districtService;
        private readonly IAmenityService _amenityService;
        private readonly IMapper _mapper;

        public HouseController(IHouseService houseService, ICategoryService categoryService, IDistrictService districtService,
            IAmenityService amenityService, IMapper mapper, IStringLocalizer<SharedResource> localizer) : base(localizer)
        {
            _houseService = houseService;
            _categoryService = categoryService;
            _districtService = districtService;
            _amenityService = amenityService;
            _mapper = mapper;
        }

        // Dropdown ve checkbox listeleri.
        // Aktif olanlar + bu evde ZATEN SEÇİLİ olanlar (pasif olsalar bile) gösterilir;
        // böylece düzenleme sırasında pasif bir kategori/olanak sessizce silinmez.
        private async Task LoadDropdownsAsync(string? selectedCategoryId = null, string? selectedDistrictId = null,
            List<string>? selectedAmenityIds = null)
        {
            selectedAmenityIds ??= new();
            var passive = " (" + L["pasif"] + ")";

            var categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Categories = categories
                .Where(x => x.IsActive || x.CategoryId == selectedCategoryId)
                .Select(x => new SelectListItem { Text = x.IsActive ? x.CategoryName : x.CategoryName + passive, Value = x.CategoryId })
                .ToList();

            var districts = await _districtService.GetAllDistrictsAsync();
            ViewBag.Districts = districts
                .Where(x => x.IsActive || x.DistrictId == selectedDistrictId)
                .Select(x => new SelectListItem { Text = x.IsActive ? x.DistrictName : x.DistrictName + passive, Value = x.DistrictId })
                .ToList();
            // Harita için bölge merkezleri (yeni ev konumu seçilirken başlangıç noktası)
            ViewBag.DistrictCenters = districts.ToDictionary(x => x.DistrictId, x => new[] { x.Latitude, x.Longitude });

            var amenities = await _amenityService.GetAllAmenitiesAsync();
            ViewBag.Amenities = amenities.Where(x => x.IsActive || selectedAmenityIds.Contains(x.AmenityId)).ToList();
        }

        public async Task<IActionResult> HouseList()
        {
            var values = await _houseService.GetAllHousesWithDetailsAsync();
            return View(values);
        }

        [HttpGet]
        public async Task<IActionResult> CreateHouse()
        {
            await LoadDropdownsAsync();
            return View(new CreateHouseDto { Latitude = 41.0082, Longitude = 28.9784 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateHouse(CreateHouseDto createHouseDto)
        {
            if (!ModelState.IsValid)
            {
                // Aynı istekte ViewBag boş: listeler tekrar yüklenmeli
                await LoadDropdownsAsync(createHouseDto.CategoryId, createHouseDto.DistrictId, createHouseDto.AmenityIds);
                return View(createHouseDto);
            }
            await _houseService.CreateHouseAsync(createHouseDto);
            Notify(L["Konaklama eklendi."]);
            return RedirectToAction("HouseList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateHouse(string id)
        {
            var value = await _houseService.GetByIdHouseAsync(id);
            if (value == null) return RedirectToAction("HouseList");
            await LoadDropdownsAsync(value.CategoryId, value.DistrictId, value.AmenityIds);
            return View(value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateHouse(UpdateHouseDto updateHouseDto)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(updateHouseDto.CategoryId, updateHouseDto.DistrictId, updateHouseDto.AmenityIds);
                return View(_mapper.Map<GetByIdHouseDto>(updateHouseDto));
            }
            await _houseService.UpdateHouseAsync(updateHouseDto);
            Notify(L["Konaklama güncellendi."]);
            return RedirectToAction("HouseList");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteHouse(string id)
        {
            var deleted = await _houseService.DeleteHouseAsync(id);
            Notify(deleted
                ? L["Konaklama silindi."]
                : L["Bu konaklamanın rezervasyonları olduğu için silinmedi, yayından kaldırıldı."], deleted ? "success" : "info");
            return RedirectToAction("HouseList");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TogglePublish(string id, bool value)
        {
            await _houseService.SetPublishedAsync(id, value);
            Notify(value ? L["Konaklama yayına alındı."] : L["Konaklama yayından kaldırıldı."]);
            return RedirectToAction("HouseList");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleFeatured(string id, bool value)
        {
            await _houseService.SetFeaturedAsync(id, value);
            Notify(value ? L["Konaklama öne çıkarıldı."] : L["Konaklama öne çıkanlardan kaldırıldı."]);
            return RedirectToAction("HouseList");
        }
    }
}
