using Microsoft.AspNetCore.Mvc;
using SatisPazarlama_Tahmin.Context;

namespace SatisPazarlama_Tahmin.ViewComponents.DashboardViewComponents
{
    public class _DashboardKpiComponentPartial : ViewComponent
    {
        private readonly BigDataOrdersDbContext _context;
        public _DashboardKpiComponentPartial(BigDataOrdersDbContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            var today = DateTime.Parse("2025-11-30");
            var yesterday = today.AddDays(-1);

            var todayOrderCount = _context.Orders.Where(x => x.OrderDate == today).Count();
            var yesterdayOrderCount = _context.Orders.Where(x => x.OrderDate == yesterday).Count();

            if (todayOrderCount > yesterdayOrderCount)
            {
                ViewBag.TrendingIcon = "zmdi zmdi-trending-up float-right";
            }
            else
            {
                ViewBag.TrendingIcon = "zmdi zmdi-trending-down float-right";
            }

            decimal changeRate = 0;
            if (yesterdayOrderCount > todayOrderCount)
            {
                changeRate = ((decimal)(todayOrderCount - yesterdayOrderCount) / yesterdayOrderCount) * 100;
            }

            if (changeRate < 0)
            {
                ViewBag.ChangeRateColor = "red";
            }
            else
            {
                ViewBag.ChangeRateColor = "green";
            }

            ViewBag.TodayOrderCount = todayOrderCount;
            ViewBag.DailyOrderChange = Math.Round(changeRate, 2);

            var dailyAverageOrders = _context.Orders.GroupBy(x => x.OrderDate.Date).Select(g => g.Count()).Average();

            double ratio = 0;
            ratio = (todayOrderCount / dailyAverageOrders) * 100.0;


            ViewBag.TodayVsAverageRatio = Math.Round(ratio, 2);
            ViewBag.TodayOrderCount = todayOrderCount;
            ViewBag.DailyOrderChange = Math.Round(changeRate, 2);
         

            var sevenDaysAgo = today.AddDays(-7);

            var totalOrders7Days = _context.Orders.Count(x => x.OrderDate >= sevenDaysAgo && x.OrderDate < today.AddDays(1));

            var cancelledOrders7Days = _context.Orders.Count(x => x.OrderStatus == "İptal Edildi" && x.OrderDate >= sevenDaysAgo && x.OrderDate < today.AddDays(1));


            decimal cancelRate = 0;
            cancelRate = ((decimal)cancelledOrders7Days / totalOrders7Days) * 100;

            ViewBag.CancelledOrders7Days = cancelledOrders7Days;
            ViewBag.CancelRate = Math.Round(cancelRate, 2);
            ViewBag.CancelColor = "red";
            ViewBag.CancelText = cancelRate > 5 ? "Yüksek İptal Oranı ⚠️" : "Normal Düzeyde";

            

           

            var totalOrders = _context.Orders.Count();

            var completedOrders = _context.Orders.Count(x => x.OrderStatus == "Teslim Edildi");
            decimal completionRate = 0;

            completionRate = ((decimal)completedOrders / totalOrders) * 100;

            ViewBag.CompletionRate = Math.Round(completionRate, 2);
            ViewBag.CompletedOrders = completedOrders;
            ViewBag.CompletionText = completionRate >= 80 ? "Mükemmel Performans 💪" : "İyileşme Devam Ediyor 📈";


            

            return View();
        }
    }
}
