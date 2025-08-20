using Microsoft.AspNetCore.Mvc;
using SellingKeysWeb.Models;
using System.Diagnostics;

namespace SellingKeysWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            ViewBag.WelcomeMessage = "Chào mừng bạn đến với SellingKeys – Nơi cung cấp key game và phần mềm uy tín!";
            ViewBag.Description = "Chúng tôi mang đến key bản quyền cho game và phần mềm với giá tốt và quy trình mua hàng nhanh chóng.";
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
