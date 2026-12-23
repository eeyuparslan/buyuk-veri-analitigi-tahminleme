using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SatisPazarlama_Tahmin.Context;

namespace SatisPazarlama_Tahmin.ViewComponents.DashboardViewComponents
{
    public class _DashboardLowStockProductsComponentPartial : ViewComponent
    {
        private readonly BigDataOrdersDbContext _context;
        public _DashboardLowStockProductsComponentPartial(BigDataOrdersDbContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            var values = _context.Products.Include(x => x.Category).Where(y => y.StockQuantity <= 9).Take(15).ToList();
            return View(values);
        }
    }
}