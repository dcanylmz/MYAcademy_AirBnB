using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirBnB.Dtos.AppUserDtos;
using MYAcademy_AirBnB.Dtos.CategoryDtos;
using MYAcademy_AirBnB.Services.Abstract;
using MYAcademy_AirBnB.Services.Concrete;

namespace MYAcademy_AirBnB.Controllers
{
    public class AppUserController : Controller
    {
        private readonly IAppUserService _appUserService;

        public AppUserController(IAppUserService appUserService)
        {
            _appUserService = appUserService;
        }

        public IActionResult CreateAppUser()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateAppUser(CreateAppUserDto createAppUserDto)
        {
            await _appUserService.CreateAppUserAsync(createAppUserDto);
            return RedirectToAction("AppUserList");
        }
        public async Task<IActionResult> AppUserList()
        {
            var values = await _appUserService.GetAllAppUsersAsync();
            return View(values);
        }

        public async Task<IActionResult> DeleteAppUser(string id)
        {
            await _appUserService.DeleteAppUserAsync(id);
            return RedirectToAction("AppUserList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateAppUser(string id)
        {
            var value = await _appUserService.GetByIdAppUserAsync(id);
            if (value == null)
                return RedirectToAction("AppUserList");

            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAppUser(UpdateAppUserDto updateAppUserDto)
        {
            await _appUserService.UpdateAppUserAsync(updateAppUserDto);
            return RedirectToAction("AppUserList");
        }
    }
}
