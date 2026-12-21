using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirBnB.Controllers.Base;
using MYAcademy_AirBnB.Dtos.AmenityDtos;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Controllers
{
    public class AmenityController : AdminControllerBase
    {
        private readonly IAmenityService _amenityService;
        private readonly IMapper _mapper;

        public AmenityController(IAmenityService amenityService, IMapper mapper, IStringLocalizer<SharedResource> localizer)
            : base(localizer)
        {
            _amenityService = amenityService;
            _mapper = mapper;
        }

        public async Task<IActionResult> AmenityList()
        {
            var values = await _amenityService.GetAllAmenitiesAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateAmenity()
        {
            return View(new CreateAmenityDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAmenity(CreateAmenityDto createAmenityDto)
        {
            if (!ModelState.IsValid) return View(createAmenityDto);
            await _amenityService.CreateAmenityAsync(createAmenityDto);
            Notify(L["Olanak eklendi."]);
            return RedirectToAction("AmenityList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateAmenity(string id)
        {
            var value = await _amenityService.GetByIdAmenityAsync(id);
            if (value == null) return RedirectToAction("AmenityList");
            return View(value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAmenity(UpdateAmenityDto updateAmenityDto)
        {
            if (!ModelState.IsValid) return View(_mapper.Map<GetByIdAmenityDto>(updateAmenityDto));
            await _amenityService.UpdateAmenityAsync(updateAmenityDto);
            Notify(L["Olanak güncellendi."]);
            return RedirectToAction("AmenityList");
        }

        // Olanak silinince konaklamalardaki referansı da temizlenir (servis $pull ile kaldırır)
        public async Task<IActionResult> DeleteAmenity(string id)
        {
            await _amenityService.DeleteAmenityAsync(id);
            Notify(L["Olanak silindi."]);
            return RedirectToAction("AmenityList");
        }
    }
}
