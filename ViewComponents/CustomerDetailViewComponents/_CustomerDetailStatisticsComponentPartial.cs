using Microsoft.AspNetCore.Mvc;
using SatisPazarlama_Tahmin.Context;

namespace BigDataOrdersDashboard.ViewComponents.CustomerDetailViewComponents
{
    public class _CustomerDetailStatisticsComponentPartial : ViewComponent
    {
        private readonly BigDataOrdersDbContext _context;
        public _CustomerDetailStatisticsComponentPartial(BigDataOrdersDbContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke(int id)
        {
            id = 8;
            ViewBag.TotalOrderCount = _context.Orders.Where(x => x.CustomerID == id).Count();

            ViewBag.CompletedOrderCount = _context.Orders.Where(x => x.CustomerID == id && x.OrderStatus == "Teslim Edildi").Count();

            ViewBag.CanceledOrderCount = _context.Orders.Where(x => x.CustomerID == id && x.OrderStatus == "İptal Edildi").Count();

            ViewBag.GetCustomerCountry = _context.Customers.Where(x => x.CustomerID == id).Select(y => y.CustomerCountry).FirstOrDefault();

            ViewBag.GetCustomerCity = _context.Customers.Where(x => x.CustomerID == id).Select(y => y.CustomerCity).FirstOrDefault();

            //ViewBag.TotalSpentMoney = _context.Orders.Where(x => x.CustomerID == id);

            return View();
        }
    }
}