using System.Diagnostics;
using InventorySystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace InventorySystem.Controllers
{
    // Controller class for handling home-related views
    public class HomeController : Controller
    {
        // Logger to log information related to this controller's actions
        private readonly ILogger<HomeController> _logger;

        // Constructor to inject the logger into the controller
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // Action to display the Index view (homepage)
        public IActionResult Index()
        {
            return View();
        }

        // Action to display the DashBoard view
        public IActionResult DashBoard()
        {
            return View();
        }

        // Action to display the Privacy view
        public IActionResult Privacy()
        {
            return View();
        }

        // Action to handle errors, used for logging and displaying error-related information
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            // Returns the Error view with the current request identifier for troubleshooting
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
