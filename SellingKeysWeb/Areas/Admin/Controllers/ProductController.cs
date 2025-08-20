using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SellingKeysWeb.Data;
using SellingKeysWeb.Models;

namespace SellingKeysWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteKey([FromBody] DeleteKeyRequest request)
        {
            var key = await _context.ProductKeys.FindAsync(request.KeyId);
            if (key == null)
                return Json(new { success = false, message = "Không tìm thấy mã key." });

            bool isUsed = await _context.OrderKeys.AnyAsync(ok => ok.ProductKeyId == key.Id);
            if (isUsed)
                return Json(new { success = false, message = "Không thể xóa key đã được bán cho người dùng." });

            _context.ProductKeys.Remove(key);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductKeys)
                .ToListAsync();

            return View(products);
        }

        public IActionResult Create()
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                if (product.ImageUpload != null)
                {
                    product.ImageUrl = await SaveImage(product.ImageUpload);
                }

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                var keyCodes = Request.Form["KeyCodes"].ToString()
                    .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var code in keyCodes)
                {
                    _context.ProductKeys.Add(new ProductKey
                    {
                        ProductId = product.Id,
                        KeyCode = code.Trim(),
                        IsUsed = false
                    });
                }

                await _context.SaveChangesAsync();
                TempData["Success"] = "Đã thêm sản phẩm thành công!";
                return RedirectToAction("Edit", new { id = product.Id });
            }

            ViewBag.Categories = _context.Categories.ToList();
            return View(product);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products
                .Include(p => p.ProductKeys)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();

            ViewBag.Categories = _context.Categories.ToList();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Product product)
        {
            if (Request.HasFormContentType && !string.IsNullOrEmpty(Request.Form["KeyCodes"]))
            {
                var dbProduct = await _context.Products
                    .Include(p => p.ProductKeys)
                    .FirstOrDefaultAsync(p => p.Id == product.Id);

                if (dbProduct == null) return NotFound();

                dbProduct.Name = product.Name;
                dbProduct.Description = product.Description;
                dbProduct.Price = product.Price;
                dbProduct.CategoryId = product.CategoryId;

                if (product.ImageUpload != null)
                {
                    dbProduct.ImageUrl = await SaveImage(product.ImageUpload);
                }

                var existingKeys = dbProduct.ProductKeys
                    .Where(k => !k.IsDeleted)
                    .Select(k => k.KeyCode)
                    .ToHashSet();

                var keyCodesRaw = Request.Form["KeyCodes"].ToString();
                var newKeys = keyCodesRaw
                    .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(k => k.Trim())
                    .Where(k => !string.IsNullOrWhiteSpace(k) && !existingKeys.Contains(k))
                    .Distinct();

                foreach (var code in newKeys)
                {
                    dbProduct.ProductKeys.Add(new ProductKey
                    {
                        ProductId = dbProduct.Id,
                        KeyCode = code,
                        IsUsed = false,
                        IsDeleted = false
                    });
                }

                if (!ModelState.IsValid)
                {
                    ViewBag.Categories = _context.Categories.ToList();
                    ViewBag.KeyCodes = keyCodesRaw;
                    return View(product);
                }

                await _context.SaveChangesAsync();
                TempData["Success"] = "Đã cập nhật sản phẩm và thêm key mới!";
                return RedirectToAction("Edit", new { id = product.Id });
            }

            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products
                .Include(p => p.ProductKeys.Where(k => !k.IsDeleted))
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();

            foreach (var key in product.ProductKeys.ToList())
            {
                _context.ProductKeys.Remove(key);
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Đã xoá sản phẩm!";
            return RedirectToAction("Index", "Dashboard");
        }

        private async Task<string> SaveImage(IFormFile image)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid() + Path.GetExtension(image.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await image.CopyToAsync(stream);

            return "/images/" + uniqueFileName;
        }

        public class DeleteKeyRequest
        {
            public int ProductId { get; set; }
            public int KeyId { get; set; }
        }
    }
}
