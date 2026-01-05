using Microsoft.AspNetCore.Mvc;

namespace BlogManagementSystem.Components
{
    public class NavbarViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}