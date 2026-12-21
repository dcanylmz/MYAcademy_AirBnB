using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirBnB.Controllers.Base;
using MYAcademy_AirBnB.Dtos.DistrictDtos;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Controllers
{
    public class DistrictController : AdminControllerBase
    {
        private readonly IDistrictService _districtService;
        private readonly IMapper _mapper;

        public DistrictController(IDistrictService districtService, IMapper mapper, IStringLocalizer<SharedResource> localizer)
            : base(localizer)
        {
            _districtService = districtService;
            _mapper = mapper;
        }

        // Liste, bölge bazlı konaklama sayısı / ortalama fiyat / gelir ile birlikte gelir
        public async Task<IActionResult> DistrictList()
        {
            var values = await _districtService.GetAllDistrictsWithStatsAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateDistrict()
        {
            return View(new CreateDistrictDto { Latitude = 41.0082, Longitude = 28.9784 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDistrict(CreateDistrictDto createDistrictDto)
        {
            if (!ModelState.IsValid) return View(createDistrictDto);
            await _districtService.CreateDistrictAsync(createDistrictDto);
            Notify(L["Bölge eklendi."]);
            return RedirectToAction("DistrictList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateDistrict(string id)
        {
            var value = await _districtService.GetByIdDistrictAsync(id);
            if (value == null) return RedirectToAction("DistrictList");
            return View(value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateDistrict(UpdateDistrictDto updateDistrictDto)
        {
            if (!ModelState.IsValid) return View(_mapper.Map<GetByIdDistrictDto>(updateDistrictDto));
            await _districtService.UpdateDistrictAsync(updateDistrictDto);
            Notify(L["Bölge güncellendi."]);
            return RedirectToAction("DistrictList");
        }

        public async Task<IActionResult> DeleteDistrict(string id)
        {
            var count = await _districtService.GetHouseCountAsync(id);
            if (count > 0)
            {
                Notify(L["Bu bölgede {0} konaklama var. Silmek yerine pasif yapabilirsiniz.", count], "error");
                return RedirectToAction("DistrictList");
            }
            await _districtService.DeleteDistrictAsync(id);
            Notify(L["Bölge silindi."]);
            return RedirectToAction("DistrictList");
        }
    }
}
