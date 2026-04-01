using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FarmaciaWeb.Data;
using FarmaciaWeb.Models;

namespace FarmaciaWeb.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ReportesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Reporte 1: Medicamentos Vencidos
        public async Task<IActionResult> Vencidos()
        {
            var vencidos = await _context.Medicamentos
                .Include(m => m.Categoria)
                .Include(m => m.Estante)
                .Where(m => m.FechaVencimiento < DateTime.Today)
                .ToListAsync();

            ViewBag.Titulo = "Medicamentos Vencidos";
            ViewBag.Fecha = DateTime.Now;
            return View(vencidos);
        }

        // Reporte 2: Medicamentos por Vencer (30 días)
        public async Task<IActionResult> PorVencer()
        {
            var porVencer = await _context.Medicamentos
                .Include(m => m.Categoria)
                .Include(m => m.Estante)
                .Where(m => m.FechaVencimiento >= DateTime.Today && m.FechaVencimiento <= DateTime.Today.AddDays(30))
                .OrderBy(m => m.FechaVencimiento)
                .ToListAsync();

            ViewBag.Titulo = "Medicamentos por Vencer (Próximos 30 días)";
            ViewBag.Fecha = DateTime.Now;
            return View(porVencer);
        }

        // Reporte 3: Inventario Completo
        public async Task<IActionResult> InventarioCompleto()
        {
            var inventario = await _context.Medicamentos
                .Include(m => m.Categoria)
                .Include(m => m.Estante)
                .OrderBy(m => m.Nombre)
                .ToListAsync();

            ViewBag.Titulo = "Inventario Completo de Medicamentos";
            ViewBag.Fecha = DateTime.Now;
            return View(inventario);
        }

        // Reporte 4: Productos con Bajo Stock
        public async Task<IActionResult> BajoStock()
        {
            var bajoStock = await _context.Medicamentos
                .Include(m => m.Categoria)
                .Include(m => m.Estante)
                .Where(m => m.Stock <= 10)
                .OrderBy(m => m.Stock)
                .ToListAsync();

            ViewBag.Titulo = "Productos con Bajo Stock (≤ 10 unidades)";
            ViewBag.Fecha = DateTime.Now;
            return View(bajoStock);
        }
    }
}