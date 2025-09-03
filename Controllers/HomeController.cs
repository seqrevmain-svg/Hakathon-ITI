using HackthonITIProject.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace HackthonITIProject.Controllers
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
            return View();
        }
        public IActionResult Shop()
        {
            return View();
        }
        public IActionResult Single()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
   
            public IActionResult Bestseller()
            {
                return View();
            }

            public IActionResult Cart()
            {
                return View();
            }

            public IActionResult Cheackout()
            {
                return View();
            }

            public IActionResult Contact()
            {
                return View();
            }

            public IActionResult NotFound404()
            {
                return View("404");
            }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
