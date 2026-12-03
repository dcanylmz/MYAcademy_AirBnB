using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_AirBnB.ViewComponents.ReviewViewComponents
{
    public class _ReviewStyleComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
