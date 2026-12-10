using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirBnB.Dtos.CityDtos;
using MYAcademy_AirBnB.Dtos.DistrictDtos;
using MYAcademy_AirBnB.Services.Abstract;
using MYAcademy_AirBnB.Services.Concrete;
using System.Runtime.CompilerServices;

namespace MYAcademy_AirBnB.Controllers
{
    public class DistrictController : Controller
    {
        private readonly IDistrictService _districtService;

        public DistrictController(IDistrictService districtService)
        {
            _districtService = districtService;
        }

        public IActionResult CreateDistrict()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateDistrict(CreateDistrictDto createDistrictDto)
        {
            await _districtService.CreateDistrictAsync(createDistrictDto);
            return RedirectToAction("DistrictList");
        }


        public async Task<IActionResult> DistrictList()
        {
            var values = await _districtService.GetAllDistrictsAsync();
            return View(values);
        }
        public async Task<IActionResult> DeleteDistrict(string id)
        {
            await _districtService.DeleteDistrictAsync(id);
            return RedirectToAction("DistrictList");
        }


        [HttpGet]
        public async Task<IActionResult> UpdateDistrict(string id)
        {
            var value = await _districtService.GetByIdDistrictAsync(id);
            if (value == null)
                return RedirectToAction("DistrictList");
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateDistrict(UpdateDistrictDto updateDistrictDto)
        {
            await _districtService.UpdateDistrictAsync(updateDistrictDto);
            return RedirectToAction("DistrictList");
        }
    }
}
