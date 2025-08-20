using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SellingKeysWeb.Data;
using SellingKeysWeb.Models;

namespace SellingKeysWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")] // Chỉ Admin mới vào được
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var totalBuyers = await _context.Orders
                .Select(o => o.UserId)
                .Distinct()
                .CountAsync();

            var today = DateTime.Today;
            var ordersToday = await _context.Orders
                .Where(o => o.OrderDate.Date == today)
                .CountAsync();

            var buyers = await _context.Orders
                .GroupBy(o => o.UserId)
                .Select(g => new
                {
                    Email = _context.Users.FirstOrDefault(u => u.Id == g.Key)!.Email,
                    LastDate = g.Max(x => x.OrderDate),
                    Total = g.Count() // ✅ Tổng số đơn đã mua
                }).ToListAsync();

            var ordersPerDay = await _context.Orders
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Date)
                .Take(7)
                .ToListAsync();

            var categories = await _context.Categories.ToListAsync();

            ViewBag.TotalBuyers = totalBuyers;
            ViewBag.OrdersToday = ordersToday;
            ViewBag.Buyers = buyers.Select(x => (x.Email, x.LastDate, x.Total)).ToList();
            ViewBag.OrdersPerDay = ordersPerDay.Select(x => (x.Date, x.Count)).ToList();
            ViewBag.Categories = categories;

            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductKeys)
                .ToListAsync();

            return View(products);
        }
    }
}
