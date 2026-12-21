using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirBnB.Controllers.Base;
using MYAcademy_AirBnB.Dtos.AppUserDtos;
using MYAcademy_AirBnB.Enums;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Controllers
{
    public class AppUserController : AdminControllerBase
    {
        private readonly IAppUserService _appUserService;
        private readonly IReservationService _reservationService;
        private readonly IMapper _mapper;

        public AppUserController(IAppUserService appUserService, IReservationService reservationService,
            IMapper mapper, IStringLocalizer<SharedResource> localizer) : base(localizer)
        {
            _appUserService = appUserService;
            _reservationService = reservationService;
            _mapper = mapper;
        }

        // Liste: rezervasyon sayısı, toplam harcama, son konaklama ve dinamik VIP segmenti ile
        public async Task<IActionResult> AppUserList(CustomerSegment? segment)
        {
            var values = await _appUserService.GetAllAppUsersWithStatsAsync();
            ViewBag.AllCustomers = values;
            ViewBag.Segment = segment;
            if (segment.HasValue) values = values.Where(x => x.Segment == segment.Value).ToList();
            return View(values);
        }

        // Müşteri detayı: iletişim + istatistik + rezervasyon geçmişi (İLİŞKİLİ SORGU)
        public async Task<IActionResult> AppUserDetail(string id)
        {
            var all = await _appUserService.GetAllAppUsersWithStatsAsync();
            var customer = all.FirstOrDefault(x => x.AppUserId == id);
            if (customer == null) return RedirectToAction("AppUserList");
            ViewBag.Reservations = await _reservationService.GetByUserAsync(id);
            return View(customer);
        }

        [HttpGet]
        public IActionResult CreateAppUser()
        {
            return View(new CreateAppUserDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAppUser(CreateAppUserDto createAppUserDto)
        {
            if (ModelState.IsValid && await _appUserService.EmailExistsAsync(createAppUserDto.Email))
                ModelState.AddModelError(nameof(createAppUserDto.Email), L["Bu e-posta adresiyle kayıtlı bir müşteri zaten var."]);
            if (!ModelState.IsValid) return View(createAppUserDto);

            await _appUserService.CreateAppUserAsync(createAppUserDto);
            Notify(L["Müşteri eklendi."]);
            return RedirectToAction("AppUserList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateAppUser(string id)
        {
            var value = await _appUserService.GetByIdAppUserAsync(id);
            if (value == null) return RedirectToAction("AppUserList");
            return View(value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAppUser(UpdateAppUserDto updateAppUserDto)
        {
            if (ModelState.IsValid && await _appUserService.EmailExistsAsync(updateAppUserDto.Email, updateAppUserDto.AppUserId))
                ModelState.AddModelError(nameof(updateAppUserDto.Email), L["Bu e-posta adresiyle kayıtlı bir müşteri zaten var."]);
            if (!ModelState.IsValid) return View(_mapper.Map<GetByIdAppUserDto>(updateAppUserDto));

            await _appUserService.UpdateAppUserAsync(updateAppUserDto);
            Notify(L["Müşteri güncellendi."]);
            return RedirectToAction("AppUserList");
        }

        // Rezervasyonu olan müşteri silinmez: geçmiş kayıtlar ve gelir raporları bozulmasın
        public async Task<IActionResult> DeleteAppUser(string id)
        {
            var reservations = await _reservationService.GetByUserAsync(id);
            if (reservations.Count > 0)
            {
                Notify(L["Bu müşterinin {0} rezervasyonu var. Silmek yerine pasif yapabilirsiniz.", reservations.Count], "error");
                return RedirectToAction("AppUserList");
            }
            await _appUserService.DeleteAppUserAsync(id);
            Notify(L["Müşteri silindi."]);
            return RedirectToAction("AppUserList");
        }
    }
}
