using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_AirBnB.ViewComponents.ReviewViewComponents
{
    public class _ReviewScriptsComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();

        }
    }
}
