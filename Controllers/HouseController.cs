using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MYAcademy_AirBnB.Dtos.HouseDtos;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Controllers
{
    public class HouseController : Controller
    {
        private readonly IHouseService _houseService;
        private readonly ICategoryService _categoryService;
        private readonly IDistrictService _districtService;
        private readonly IAmenityService _amenityService;

        public HouseController(IHouseService houseService,
                               ICategoryService categoryService,
                               IDistrictService districtService,
                               IAmenityService amenityService)
        {
            _houseService = houseService;
            _categoryService = categoryService;
            _districtService = districtService;
            _amenityService = amenityService;
        }
        private async Task LoadDropdownsAsync()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Categories = categories
                .Where(x => x.IsActive)                          // pasif kategori seçilemesin
                .Select(x => new SelectListItem
                {
                    Text = x.CategoryName,                       // kullanıcı bunu görür
                    Value = x.CategoryId                         // form bunu gönderir
                })
                .ToList();


            // Bölgeler için de aynısı → ViewBag.Districts
            var districts = await _districtService.GetAllDistrictsAsync();

            ViewBag.Districts = districts
                .Where(x => x.IsActive)
                .Select(x => new SelectListItem
                {
                    Text = x.DistrictName,
                    Value = x.DistrictId
                })
                .ToList();

            var amenities = await _amenityService.GetAllAmenitiesAsync();
            ViewBag.Amenities = amenities.Where(x => x.IsActive).ToList();
        }

        [HttpGet]
        public async Task<IActionResult> CreateHouse()
        {
            await LoadDropdownsAsync();
            return View(new CreateHouseDto());
        }

        [HttpPost]

        public async Task<IActionResult> CreateHouse(CreateHouseDto createHouseDto)
        {
            await _houseService.CreateHouseAsync(createHouseDto);
            return RedirectToAction("HouseList");
        }

        public async Task<IActionResult> HouseList()
        {
            var values = await _houseService.GetAllHousesWithDetailsAsync();
            return View(values);
        }
    }


}
