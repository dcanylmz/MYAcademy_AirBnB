using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirBnB.Controllers.Base;
using MYAcademy_AirBnB.Dtos.CityDtos;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Controllers
{
    // Not: Case tek şehir (İstanbul) için olduğu için bu modül menüde gösterilmez; derslerden kalan örnek CRUD'dur.
    public class CityController : AdminControllerBase
    {
        private readonly ICityService _cityService;
        private readonly IMapper _mapper;

        public CityController(ICityService cityService, IMapper mapper, IStringLocalizer<SharedResource> localizer) : base(localizer)
        {
            _cityService = cityService;
            _mapper = mapper;
        }

        public async Task<IActionResult> CityList() => View(await _cityService.GetAllCitiesAsync());

        [HttpGet]
        public IActionResult CreateCity() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCity(CreateCityDto createCityDto)
        {
            if (!ModelState.IsValid) return View(createCityDto);
            await _cityService.CreateCityAsync(createCityDto);
            return RedirectToAction("CityList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateCity(string id)
        {
            var value = await _cityService.GetByIdCityAsync(id);
            if (value == null) return RedirectToAction("CityList");
            return View(value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCity(UpdateCityDto updateCityDto)
        {
            if (!ModelState.IsValid) return View(_mapper.Map<GetByIdCityDto>(updateCityDto));
            await _cityService.UpdateCityAsync(updateCityDto);
            return RedirectToAction("CityList");
        }

        public async Task<IActionResult> DeleteCity(string id)
        {
            await _cityService.DeleteCityAsync(id);
            return RedirectToAction("CityList");
        }
    }
}
