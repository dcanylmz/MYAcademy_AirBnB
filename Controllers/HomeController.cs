using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirBnB.Models;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        private readonly IStayService _stayService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IStayService stayService, ILogger<HomeController> logger)
        {
            _stayService = stayService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _stayService.GetHomeAsync());
        }

        // Global hata sayfası (UseExceptionHandler buraya yönlendirir)
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var feature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            if (feature?.Error != null)
                _logger.LogError(feature.Error, "Beklenmeyen hata: {Path}", feature.Path);
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // 404 vb. durum kodları için sayfa
        public IActionResult HttpStatus(int code)
        {
            ViewBag.Code = code;
            return View("StatusCode");
        }
    }
}
