using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_AirBnB.Controllers
{
    // Eski şablon sayfası: artık Dashboard'a yönlendirir
    public class AdminLayoutController : Controller
    {
        public IActionResult Index() => RedirectToAction("Index", "Dashboard");
    }
}
