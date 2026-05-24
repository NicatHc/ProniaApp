using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProniaApp.DAL;
using ProniaApp.Models;
using ProniaApp.Services;

namespace ProniaApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IFileUploadService _fileUploadService;
        private const string DefaultImagePath = "uploads/products/no-image.svg";

        public ProductController(AppDbContext context, IFileUploadService fileUploadService)
        {
            _context = context;
            _fileUploadService = fileUploadService;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.Include(p => p.Category).ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> Create()
        {
            await LoadCategoriesAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            ModelState.Remove(nameof(Product.Category));

            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return View(product);
            }
            if (await _context.Products.AnyAsync(a => a.Name == product.Name))
            {
                ModelState.AddModelError("Name", "Bu adda məhsul artıq mövcuddur");
                await LoadCategoriesAsync();
                return View(product);
            }

            try
            {
                product.ImageUrl = product.ImageUpload != null
                    ? await _fileUploadService.SaveImageAsync(product.ImageUpload)
                    : DefaultImagePath;

                await _context.Products.AddAsync(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(Product.ImageUpload), ex.Message);
                await LoadCategoriesAsync();
                return View(product);
            }
        }

        public async Task<IActionResult> Update(int? id)
        {
            if (id == null || id < 1) return BadRequest();

            Product product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            await LoadCategoriesAsync(product.CategoryId);
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int? id, Product product)
        {
            if (id == null || id < 1 || id != product.Id) return BadRequest();

            ModelState.Remove(nameof(Product.Category));
            ModelState.Remove(nameof(Product.ImageUpload));

            Product existed = await _context.Products.FindAsync(id);
            if (existed == null) return NotFound();

            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync(product.CategoryId);
                return View(product);
            }

            if (await _context.Products.AnyAsync(p => p.Name == product.Name && p.Id != id))
            {
                ModelState.AddModelError("Name", "Bu adda məhsul artıq var");
                await LoadCategoriesAsync(product.CategoryId);
                return View(product);
            }

            try
            {
                if (product.ImageUpload != null)
                {
                    if (existed.ImageUrl != DefaultImagePath)
                        _fileUploadService.DeleteImage(existed.ImageUrl);

                    existed.ImageUrl = await _fileUploadService.SaveImageAsync(product.ImageUpload);
                }

                existed.Name = product.Name;
                existed.Description = product.Description;
                existed.Price = product.Price;
                existed.CategoryId = product.CategoryId;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(Product.ImageUpload), ex.Message);
                await LoadCategoriesAsync(product.CategoryId);
                return View(product);
            }
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || id < 1) return BadRequest();

            Product product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            if (product.ImageUrl != DefaultImagePath)
                _fileUploadService.DeleteImage(product.ImageUrl);

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadCategoriesAsync(int? selectedId = null)
        {
            ViewBag.Categories = await _context.Categories.ToListAsync();
        }
    }
}