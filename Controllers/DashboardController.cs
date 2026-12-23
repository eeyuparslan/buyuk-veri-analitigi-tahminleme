using Microsoft.AspNetCore.Mvc;

namespace SatisPazarlama_Tahmin.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
