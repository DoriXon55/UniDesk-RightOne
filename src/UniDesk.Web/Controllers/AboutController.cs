using Microsoft.AspNetCore.Mvc;

namespace UniDesk.Web.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
