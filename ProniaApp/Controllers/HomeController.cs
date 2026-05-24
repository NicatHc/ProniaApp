using Microsoft.AspNetCore.Mvc;
using ProniaApp.DAL;
using ProniaApp.Models;
using ProniaApp.ViewModels;
using System.Diagnostics;

namespace ProniaApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {

            HomeVM vm = new HomeVM
            {
                Products = _context.Products.ToList()
            };


            return View(vm);
        }
    }
}
