using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.ViewComponents.ReviewViewComponents
{
    public class _ReviewStatisticsComponentPartial : ViewComponent
    {
        private readonly IReviewService _reviewService;

        public _ReviewStatisticsComponentPartial(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            ViewBag.TotalReviewCount = await _reviewService.GetTotalReviewCountAsync();
            ViewBag.AverageRating = await _reviewService.GetAverageRatingAsync();
            ViewBag.Last30DaysReview = await _reviewService.GetLast30DaysReviewCountAsync();
            return View();
        }
    }
}
