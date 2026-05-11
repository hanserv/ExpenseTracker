using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.WebApp.Areas.Regular.Controllers
{
    [Area("Regular")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
