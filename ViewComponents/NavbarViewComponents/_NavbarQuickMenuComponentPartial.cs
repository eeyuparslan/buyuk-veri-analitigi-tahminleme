using Microsoft.AspNetCore.Mvc;

namespace SatisPazarlama_Tahmin.ViewComponents.NavbarViewComponents
{
    public class _NavbarQuickMenuComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
