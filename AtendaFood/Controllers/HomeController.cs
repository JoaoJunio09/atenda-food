using Microsoft.AspNetCore.Mvc;

namespace AtendaFood.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
