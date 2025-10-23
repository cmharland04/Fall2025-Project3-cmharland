using Fall2025_Project3_cmharland.Data;
using Fall2025_Project3_cmharland.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using System.Diagnostics;

namespace Fall2025_Project3_cmharland.Controllers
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

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpGet("/_dbcheck")]
        public ContentResult DbCheck([FromServices] ApplicationDbContext _db)
        {
            DbConnection c = _db.Database.GetDbConnection();
            return Content($"DataSource: {c.DataSource}\nDatabase: {c.Database}");
        }
    }
}
