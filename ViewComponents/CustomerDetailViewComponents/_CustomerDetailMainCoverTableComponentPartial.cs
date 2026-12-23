
using Microsoft.AspNetCore.Mvc;
using SatisPazarlama_Tahmin.Context;

namespace SatisPazarlama_Tahmin.ViewComponents.CustomerDetailViewComponents
{
    public class _CustomerDetailMainCoverTableComponentPartial : ViewComponent
    {
        private readonly BigDataOrdersDbContext _context;
        public _CustomerDetailMainCoverTableComponentPartial(BigDataOrdersDbContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var value = _context.Customers.Where(x => x.CustomerID == 8).FirstOrDefault();
            return View(value);
        }
    }
}