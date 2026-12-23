using Microsoft.AspNetCore.Mvc;

namespace SatisPazarlama_Tahmin.ViewComponents.AdminLayoutViewComponents
{
    public class _AdminLayoutScriptsComponentPartial:ViewComponent
    {
         public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
