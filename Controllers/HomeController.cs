using Microsoft.AspNetCore.Mvc;

namespace PowerFit.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Planos()
        {
            return View();
        }

        public IActionResult Contato()
        {
            return View();
        }
    }
}
