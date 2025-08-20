using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using SellingKeysWeb.Data;
using SellingKeysWeb.Models;

namespace SellingKeysWeb.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        const string CARTKEY = "cart";

        public IActionResult Index()
        {
            var cart = GetCart();
            return View(cart);
        }

        public IActionResult AddToCart(int id)
        {
            var product = _context.Products
                .Include(p => p.ProductKeys)
                .FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                var message = "Không tìm thấy sản phẩm!";
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return Json(new { success = false, message });

                TempData["Error"] = message;
                return RedirectToAction("Index", "Product");
            }

            var availableKeys = product.ProductKeys?.Count(k => !k.IsUsed && !k.IsDeleted) ?? 0;

            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.Product.Id == id);
            int totalQuantityInCart = cart.Where(c => c.Product.Id == id).Sum(c => c.Quantity);

            if (availableKeys <= totalQuantityInCart)
            {
                var message = $"Số lượng key không còn cho sản phẩm \"{product.Name}\"!";
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return Json(new { success = false, message });

                TempData["Error"] = message;
                return RedirectToAction("Index", "Product");
            }

            if (item != null)
                item.Quantity++;
            else
                cart.Add(new CartItem { Product = product, Quantity = 1 });

            SaveCart(cart);

            var successMsg = "Sản phẩm đã được thêm vào giỏ!";
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return Json(new { success = true, message = successMsg });

            TempData["Success"] = successMsg;
            return RedirectToAction("Index", "Product");
        }


        public IActionResult RemoveFromCart(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.Product.Id == id);
            if (item != null)
                cart.Remove(item);

            SaveCart(cart);
            return RedirectToAction("Index");
        }

        [Authorize]
        public async Task<IActionResult> Checkout()
        {
            var cart = GetCart();
            if (!cart.Any())
            {
                TempData["Error"] = "Giỏ hàng trống!";
                return RedirectToAction("Index");
            }

            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.Now,
                TotalPrice = 0,
                OrderDetails = new List<OrderDetail>()
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            foreach (var item in cart)
            {
                var availableKeys = await _context.ProductKeys
                    .Where(k => k.ProductId == item.Product.Id && !k.IsUsed && !k.IsDeleted)
                    .Take(item.Quantity)
                    .ToListAsync();

                if (availableKeys.Count < item.Quantity)
                {
                    TempData["Error"] = $"Không đủ mã kích hoạt cho sản phẩm: {item.Product.Name}";
                    return RedirectToAction("Index");
                }

                order.OrderDetails.Add(new OrderDetail
                {
                    OrderId = order.Id,
                    ProductId = item.Product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = item.Product.Price
                });

                foreach (var key in availableKeys)
                {
                    key.IsUsed = true;
                    key.IsDeleted = true;

                    _context.OrderKeys.Add(new OrderKey
                    {
                        OrderId = order.Id,
                        ProductKeyId = key.Id
                    });
                }

                order.TotalPrice += item.Product.Price * item.Quantity;
            }

            await _context.SaveChangesAsync();
            ClearCart();

            TempData["Success"] = "Đã thanh toán thành công!";
            return RedirectToAction("Success");
        }

        public IActionResult Success()
        {
            return View();
        }

        // ✅ API: Kiểm tra số lượng key còn lại (AJAX sử dụng)
        [HttpGet]
        public IActionResult CheckKeyAvailability(int productId)
        {
            var product = _context.Products
                .Include(p => p.ProductKeys)
                .FirstOrDefault(p => p.Id == productId);

            if (product == null)
                return Json(new { available = false, message = "Sản phẩm không tồn tại." });

            int availableKeys = product.ProductKeys.Count(k => !k.IsUsed && !k.IsDeleted);

            var cart = GetCart();
            int quantityInCart = cart.Where(c => c.Product.Id == productId).Sum(c => c.Quantity);

            if (quantityInCart >= availableKeys)
            {
                return Json(new
                {
                    available = false,
                    message = "Số lượng key không còn cho sản phẩm này, vui lòng chọn cái khác!"
                });
            }

            return Json(new { available = true });
        }

        private List<CartItem> GetCart()
        {
            var session = HttpContext.Session.GetString(CARTKEY);
            if (session != null)
            {
                var settings = new JsonSerializerSettings
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                };
                return JsonConvert.DeserializeObject<List<CartItem>>(session, settings)!;
            }

            return new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            var settings = new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            };

            HttpContext.Session.SetString(CARTKEY, JsonConvert.SerializeObject(cart, settings));
        }

        private void ClearCart()
        {
            HttpContext.Session.Remove(CARTKEY);
        }
    }

    public class CartItem
    {
        public Product Product { get; set; } = null!;
        public int Quantity { get; set; }
    }
}
