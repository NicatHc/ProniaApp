using Microsoft.AspNetCore.Mvc;
using ProniaApp.DAL;

namespace ProniaApp.Areas.Admin.Controllers
{
        [Area("Admin")]
        public class DashboardController : Controller
        {
            private readonly AppDbContext _context;

            public DashboardController(AppDbContext context)
            {
                _context = context;
            }
            public IActionResult Index()
            {
                return View();
            }
        }
}
