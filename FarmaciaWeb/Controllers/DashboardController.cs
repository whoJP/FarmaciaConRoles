using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FarmaciaWeb.Data;
using FarmaciaWeb.Models;
using System.Linq;
using System.Threading.Tasks;

namespace FarmaciaWeb.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var hoy = DateTime.Today;

            var medicamentos = await _context.Medicamentos
                .Include(m => m.Categoria)
                .Include(m => m.Estante)
                .ToListAsync();

            var model = new DashboardViewModel
            {
                TotalMedicamentos = medicamentos.Count,
                MedicamentosVencidos = medicamentos.Count(m => m.FechaVencimiento < hoy),
                MedicamentosPorVencer30 = medicamentos.Count(m => m.FechaVencimiento >= hoy && m.FechaVencimiento <= hoy.AddDays(30)),
                MedicamentosPorVencer60 = medicamentos.Count(m => m.FechaVencimiento >= hoy.AddDays(31) && m.FechaVencimiento <= hoy.AddDays(60)),
                MedicamentosPorVencer90 = medicamentos.Count(m => m.FechaVencimiento >= hoy.AddDays(61) && m.FechaVencimiento <= hoy.AddDays(90)),
                ProductosBajoStock = medicamentos.Count(m => m.Stock <= 10),
                TotalCategorias = await _context.Categorias.CountAsync(),
                TotalEstantes = await _context.Estantes.CountAsync(),
                MedicamentosActivos = medicamentos.Count(m => m.Estado),
                MedicamentosInactivos = medicamentos.Count(m => !m.Estado),
                MedicamentosPorCategoria = medicamentos
                    .GroupBy(m => m.Categoria.Nombre)
                    .Select(g => new MedicamentoPorCategoria { Categoria = g.Key, Cantidad = g.Count() })
                    .ToList(),
                MedicamentosPorEstante = medicamentos
                    .GroupBy(m => m.Estante.Nombre)
                    .Select(g => new MedicamentoPorEstante { Estante = g.Key, Cantidad = g.Count() })
                    .ToList()
            };

            return View(model);
        }
    }
}