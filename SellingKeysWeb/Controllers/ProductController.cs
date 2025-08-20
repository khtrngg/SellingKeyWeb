using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SellingKeysWeb.Data;
using SellingKeysWeb.Models;

namespace SellingKeysWeb.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Product
        public async Task<IActionResult> Index(string? search, string? sort)
        {
            var products = _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductKeys)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                products = products.Where(p =>
                    p.Name.Contains(search) ||
                    p.Id.ToString().Contains(search));
            }

            if (sort == "asc")
                products = products.OrderBy(p => p.Price);
            else if (sort == "desc")
                products = products.OrderByDescending(p => p.Price);

            ViewBag.Search = search;
            ViewBag.Sort = sort;

            return View(await products.ToListAsync());
        }

        // GET: /Product/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductKeys)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound();

            ViewBag.RemainingKeys = product.ProductKeys?.Count(k => !k.IsUsed && !k.IsDeleted) ?? 0;

            // ✅ Để Details.cshtml nhận được TempData alert
            ViewBag.Success = TempData["Success"];
            ViewBag.Error = TempData["Error"];

            return View(product);
        }

        // ✅ AJAX API: lấy số lượng key còn lại
        [HttpGet]
        public async Task<IActionResult> GetKeyCount(int id)
        {
            var count = await _context.ProductKeys
                .CountAsync(k => k.ProductId == id && !k.IsUsed && !k.IsDeleted);

            return Json(new { count });
        }
    }
}
