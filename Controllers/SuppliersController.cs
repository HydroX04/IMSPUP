using System.Diagnostics;
using InventorySystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace InventorySystem.Controllers
{
    public class SuppliersController : Controller
    {
        private readonly ILogger<SuppliersController> _logger;

        public SuppliersController(ILogger<SuppliersController> logger)
        {
            _logger = logger;
        }

        [Route("Index")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
