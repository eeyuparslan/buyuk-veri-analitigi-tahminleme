using Microsoft.AspNetCore.Mvc;

namespace SatisPazarlama_Tahmin.Controllers
{
    public class AdminLayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
