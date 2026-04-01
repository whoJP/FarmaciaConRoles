using FarmaciaWeb.Data;
using FarmaciaWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FarmaciaWeb.Controllers
{
    [Authorize(Roles = "Administrador,Farmaceutico")]
    public class MedicamentosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MedicamentosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Medicamentos
        public async Task<IActionResult> Index()
        {
            var medicamentos = await _context.Medicamentos
                .Include(m => m.Categoria)
                .Include(m => m.Estante)
                .ToListAsync();

            // Para los filtros
            ViewBag.Categorias = await _context.Categorias.ToListAsync();
            ViewBag.Estantes = await _context.Estantes.ToListAsync();

            return View(medicamentos);
        }

        // GET: Medicamentos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicamento = await _context.Medicamentos
                .Include(m => m.Categoria)
                .Include(m => m.Estante)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (medicamento == null)
            {
                return NotFound();
            }

            return View(medicamento);
        }

        // GET: Medicamentos/Create
        public async Task<IActionResult> Create()
        {
            // Cargar categorías y estantes para los dropdowns
            ViewData["CategoriaId"] = new SelectList(await _context.Categorias.ToListAsync(), "Id", "Nombre");
            ViewData["EstanteId"] = new SelectList(await _context.Estantes.ToListAsync(), "Id", "Nombre");

            return View();
        }

        // POST: Medicamentos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Precio,Stock,FechaVencimiento,Descripcion,Estado,CategoriaId,EstanteId")] Medicamento medicamento)
        {
            // DEPURACIÓN: Ver qué valores llegan
            System.Diagnostics.Debug.WriteLine($"CategoriaId recibido: {medicamento.CategoriaId}");
            System.Diagnostics.Debug.WriteLine($"EstanteId recibido: {medicamento.EstanteId}");
            // Remover errores de navegación para evitar validación circular
            ModelState.Remove("Categoria");
            ModelState.Remove("Estante");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(medicamento);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Medicamento creado correctamente";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Error al guardar: {ex.Message}";
                }
            }

            // Si llegamos aquí, hubo un error, recargar los dropdowns
            ViewData["CategoriaId"] = new SelectList(await _context.Categorias.ToListAsync(), "Id", "Nombre", medicamento.CategoriaId);
            ViewData["EstanteId"] = new SelectList(await _context.Estantes.ToListAsync(), "Id", "Nombre", medicamento.EstanteId);

            return View(medicamento);
        }

        // GET: Medicamentos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicamento = await _context.Medicamentos.FindAsync(id);
            if (medicamento == null)
            {
                return NotFound();
            }

            // Cargar las listas para los dropdowns usando ViewData
            ViewData["CategoriaId"] = new SelectList(await _context.Categorias.ToListAsync(), "Id", "Nombre", medicamento.CategoriaId);
            ViewData["EstanteId"] = new SelectList(await _context.Estantes.ToListAsync(), "Id", "Nombre", medicamento.EstanteId);

            return View(medicamento);
        }

        // POST: Medicamentos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        // POST: Medicamentos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Precio,Stock,FechaVencimiento,Descripcion,Estado,CategoriaId,EstanteId")] Medicamento medicamento)
        {
            if (id != medicamento.Id)
            {
                return NotFound();
            }

            // Remover errores de navegación
            ModelState.Remove("Categoria");
            ModelState.Remove("Estante");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(medicamento);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Medicamento actualizado correctamente";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MedicamentoExists(medicamento.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            // Si hay error, recargar los dropdowns
            ViewData["CategoriaId"] = new SelectList(await _context.Categorias.ToListAsync(), "Id", "Nombre", medicamento.CategoriaId);
            ViewData["EstanteId"] = new SelectList(await _context.Estantes.ToListAsync(), "Id", "Nombre", medicamento.EstanteId);

            return View(medicamento);
        }

        // GET: Medicamentos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicamento = await _context.Medicamentos
                .Include(m => m.Categoria)
                .Include(m => m.Estante)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (medicamento == null)
            {
                return NotFound();
            }

            return View(medicamento);
        }

        // POST: Medicamentos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var medicamento = await _context.Medicamentos.FindAsync(id);
            if (medicamento != null)
            {
                _context.Medicamentos.Remove(medicamento);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MedicamentoExists(int id)
        {
            return _context.Medicamentos.Any(e => e.Id == id);
        }
        // GET: Medicamentos/InventarioInteligente
        public async Task<IActionResult> InventarioInteligente()
        {
            var hoy = DateTime.Today;

            var medicamentos = await _context.Medicamentos
                .Include(m => m.Categoria)
                .Include(m => m.Estante)
                .ToListAsync();

            var vencidos = medicamentos.Where(m => m.FechaVencimiento < hoy).ToList();
            var porVencer30 = medicamentos.Where(m => m.FechaVencimiento >= hoy && m.FechaVencimiento <= hoy.AddDays(30)).ToList();
            var porVencer60 = medicamentos.Where(m => m.FechaVencimiento >= hoy.AddDays(31) && m.FechaVencimiento <= hoy.AddDays(60)).ToList();
            var porVencer90 = medicamentos.Where(m => m.FechaVencimiento >= hoy.AddDays(61) && m.FechaVencimiento <= hoy.AddDays(90)).ToList();
            var bajoStock = medicamentos.Where(m => m.Stock <= 10).ToList();

            ViewBag.Vencidos = vencidos;
            ViewBag.PorVencer30 = porVencer30;
            ViewBag.PorVencer60 = porVencer60;
            ViewBag.PorVencer90 = porVencer90;
            ViewBag.BajoStock = bajoStock;

            return View(medicamentos);
        }
    }
}
