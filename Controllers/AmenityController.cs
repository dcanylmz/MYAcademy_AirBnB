using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirBnB.Dtos.AmenityDtos;
using MYAcademy_AirBnB.Dtos.AppUserDtos;
using MYAcademy_AirBnB.Services.Abstract;
using MYAcademy_AirBnB.Services.Concrete;

namespace MYAcademy_AirBnB.Controllers
{
    public class AmenityController : Controller
    {
        private readonly IAmenityService _amenityService;

        public AmenityController(IAmenityService amenityService)
        {
            _amenityService = amenityService;
        }

        public IActionResult CreateAmenity()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAmenity(CreateAmenityDto createAmenityDto)
        {
            await _amenityService.CreateAmenityAsync(createAmenityDto);
            return RedirectToAction("AmenityList");
        }
        public async Task<IActionResult> AmenityList()
        {
            var values = await _amenityService.GetAllAmenitiesAsync();
            return View(values);
        }

        public async Task<IActionResult> DeleteAmenity(string id)
        {
            await _amenityService.DeleteAmenityAsync(id);
            return RedirectToAction("AmenityList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateAmenity(string id)
        {
            var value = await _amenityService.GetByIdAmenityAsync(id);
            if (value == null)
                return RedirectToAction("AmenityList");

            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAmenity(UpdateAmenityDto updateAmenityDto)
        {
            await _amenityService.UpdateAmenityAsync(updateAmenityDto);
            return RedirectToAction("AmenityList");
        }
    }
}
