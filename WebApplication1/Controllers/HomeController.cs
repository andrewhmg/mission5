using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication1.Models; // Ensure this matches your actual Project/Namespace name

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> _logger)
        {
            _logger = _logger;
        }

        // This action renders the Index.cshtml (Your Paragliding Hobby Page)
        public IActionResult Index()
        {
            return View();
        }

        // This action renders the Calculator.cshtml (Your Tutoring Calculator Page)
        public IActionResult Calculator()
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