using Microsoft.AspNetCore.Mvc;
using SatisPazarlama_Tahmin.Context;

namespace SatisPazarlama_Tahmin.ViewComponents.DashboardViewComponents
{
    public class _DashboardSubStatisticsComponentPartial : ViewComponent
    {
        private readonly BigDataOrdersDbContext _context;
        public _DashboardSubStatisticsComponentPartial(BigDataOrdersDbContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            ViewBag.CategoryCount = _context.Categories.Count();
            ViewBag.ProductCount = _context.Products.Count();
            ViewBag.CustomerCount = _context.Customers.Count();
            ViewBag.OrderCount = _context.Orders.Count();
            ViewBag.CountryCount = _context.Customers.Select(x => x.CustomerCountry).Distinct().Count();
            ViewBag.CityCount = _context.Customers.Select(x => x.CustomerCity).Distinct().Count();

            return View();
        }
    }
}