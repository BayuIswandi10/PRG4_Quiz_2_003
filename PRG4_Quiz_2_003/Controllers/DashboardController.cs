using Microsoft.AspNetCore.Mvc;

namespace PRG4_Quiz_2_007.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
