using Microsoft.AspNetCore.Mvc;

namespace SatisPazarlama_Tahmin.ViewComponents.DashboardViewComponents
{
    public class _DashboardBlockHeaderComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke ()
        {
            return View();
        }
    }
}
