using Microsoft.AspNetCore.Mvc;
using SatisPazarlama_Tahmin.Context;

namespace SatisPazarlama_Tahmin.ViewComponents.DashboardViewComponents
{
    public class _DashboardMainChartComponentPartial : ViewComponent
    {
        private readonly BigDataOrdersDbContext _context;
        public _DashboardMainChartComponentPartial(BigDataOrdersDbContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            #region Main_Statistics
            var today = DateTime.Parse("2025-11-30");

            var todaySalesCompleted = _context.Orders
                .Where(o => o.OrderDate >= today && o.OrderDate < today.AddDays(1) && o.OrderStatus == "Teslim Edildi")
                .Join(_context.Products,
                      order => order.ProductID,
                      product => product.ProductID,
                      (order, product) => new { order.Quantity, product.UnitPrice })
                .Sum(x => x.Quantity * x.UnitPrice);

            ViewBag.TodaySales = Math.Round(todaySalesCompleted, 2);


            var todaySalesShipped = _context.Orders
             .Where(o => o.OrderDate >= today && o.OrderDate < today.AddDays(1) && o.OrderStatus == "Kargoya Verildi")
             .Join(_context.Products,
                   order => order.ProductID,
                   product => product.ProductID,
                   (order, product) => new { order.Quantity, product.UnitPrice })
             .Sum(x => x.Quantity * x.UnitPrice);

            ViewBag.TodaySalesShipped = Math.Round(todaySalesShipped, 2);


            var todaySalesPreparing = _context.Orders
            .Where(o => o.OrderDate >= today && o.OrderDate < today.AddDays(1) && o.OrderStatus == "Hazırlanıyor")
            .Join(_context.Products,
                  order => order.ProductID,
                  product => product.ProductID,
                  (order, product) => new { order.Quantity, product.UnitPrice })
            .Sum(x => x.Quantity * x.UnitPrice);

            ViewBag.TodaySalesPreparing = Math.Round(todaySalesPreparing, 2);

            #endregion

            #region Main_Chart
            var sixMonthsAgo = DateTime.Today.AddMonths(-6);

            var monthlySalesRaw = _context.Orders
                .Where(o => o.OrderDate >= sixMonthsAgo)
                .GroupBy(o => new {
                    o.OrderDate.Year,
                    o.OrderDate.Month,
                    o.OrderStatus
                })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Durum = g.Key.OrderStatus,
                    SatisAdedi = g.Count()
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToList();

            var monthlySales = monthlySalesRaw.Select(x => new
            {
                Ay = $"{x.Year}-{x.Month:D2}",
                x.Durum,
                x.SatisAdedi
            }).ToList();

           
            ViewBag.MonthlySalesJson = System.Text.Json.JsonSerializer.Serialize(monthlySales);



            #endregion

            return View();
        }
    }
}