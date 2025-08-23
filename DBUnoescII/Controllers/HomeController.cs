using DBUnoescII.Data;
using DBUnoescII.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace DBUnoescII.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly FlowerContext _context;

        public HomeController(
            ILogger<HomeController> logger, FlowerContext context
            )
        {
            _logger = logger;
            _context = context; 
        }

        public IActionResult Index()
        {
            var dados = _context.Client!
                .Include(c => c.FlowerClients!)
                .ThenInclude(e => e.Flower)
                .AsNoTracking()
                .ToList();

            return View(dados);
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
