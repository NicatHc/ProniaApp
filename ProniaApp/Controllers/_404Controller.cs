using Microsoft.AspNetCore.Mvc;

namespace ProniaApp.Controllers
{
    public class _404Controller : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
