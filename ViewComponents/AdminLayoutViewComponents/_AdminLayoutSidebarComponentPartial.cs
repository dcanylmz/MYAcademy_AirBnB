using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.ViewComponents.AdminLayoutViewComponents
{
    public class _AdminLayoutSidebarComponentPartial : ViewComponent
    {
        private readonly IReservationService _reservationService;

        public _AdminLayoutSidebarComponentPartial(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Menüdeki "onay bekleyen rezervasyon" rozeti. Veritabanı hatası menüyü bozmamalı.
            try { ViewBag.PendingCount = await _reservationService.CountPendingAsync(); }
            catch { ViewBag.PendingCount = 0L; }
            return View();
        }
    }
}
