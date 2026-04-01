using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FarmaciaWeb.Data;
using FarmaciaWeb.Models;
using System.Diagnostics;

namespace FarmaciaWeb.Controllers
{
    [Authorize]  // Cualquier usuario autenticado puede ver
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var medicamentos = await _context.Medicamentos
                .Include(m => m.Categoria)
                .Include(m => m.Estante)
                .Where(m => m.Estado == true)  // Solo mostrar activos
                .ToListAsync();
            return View(medicamentos);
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