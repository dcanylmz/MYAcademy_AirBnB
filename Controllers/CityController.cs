using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirBnB.Dtos.CityDtos;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Controllers
{
    public class CityController : Controller
    {
        private readonly ICityService _cityService;

        public CityController(ICityService cityService)
        {
            _cityService = cityService;
        }

        public IActionResult CreateCity()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateCity(CreateCityDto createCityDto)
        {
            await _cityService.CreateCityAsync(createCityDto);
            return RedirectToAction("CityList");
        }


        public async Task<IActionResult> CityList()
        {
            var values = await _cityService.GetAllCitiesAsync();
            return View(values);
        }
        public async Task<IActionResult> DeleteCity(string id)
        {
            await _cityService.DeleteCityAsync(id);
            return RedirectToAction("CityList");
        }


        [HttpGet]
        public async Task<IActionResult> UpdateCity(string id)
        {
            var value = await _cityService.GetByIdCityAsync(id);
            if (value == null)
                return RedirectToAction("CityList");
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCity(UpdateCityDto updateCityDto)
        {
            await _cityService.UpdateCityAsync(updateCityDto);
            return RedirectToAction("CityList");
        }
    }
}
