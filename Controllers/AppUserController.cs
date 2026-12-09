using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirBnB.Dtos.AppUserDtos;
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
    }
}
