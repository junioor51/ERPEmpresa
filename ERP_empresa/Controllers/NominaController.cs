using ErpEmpresa.Models;
using ErpEmpresa.Data;
using ErpEmpresa.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ErpEmpresa.Controllers
{
    public class NominaController : Controller
    {
        private readonly ErpDbContext _context;
        private readonly INominaService _nominaService;

        public NominaController(ErpDbContext context, INominaService nominaService)
        {
            _context = context;
            _nominaService = nominaService;
        }

        public async Task<IActionResult> Index()
        {
            var nominas = await _context.NominasCabecera
                .Where(n => n.Activo)
                .OrderByDescending(n => n.PeriodoFin)
                .ToListAsync();
            return View(nominas);
        }

        public async Task<IActionResult> Procesar()
        {
            ViewBag.Empleados = await _context.Empleados.Where(e => e.Activo).ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Procesar(DateTime periodoInicio, DateTime periodoFin)
        {
            try
            {
                var nomina = await _nominaService.ProcesarNomina(periodoInicio, periodoFin);
                return RedirectToAction("Detalle", new { id = nomina.NominaID });
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index");
            }
        }

        public async Task<IActionResult> Detalle(int id)
        {
            var nomina = await _context.NominasCabecera
                .Include(n => n.Detalles)
                    .ThenInclude(d => d.Empleado)
                .FirstOrDefaultAsync(n => n.NominaID == id && n.Activo);

            if (nomina == null) return NotFound();
            return View(nomina);
        }

        public async Task<IActionResult> ExportarExcel(int id)
        {
            var bytes = await _nominaService.ExportarExcel(id);
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Nomina_{id}.xlsx");
        }

        public async Task<IActionResult> ExportarPDF(int id)
        {
            var bytes = await _nominaService.ExportarPDF(id);
            return File(bytes, "application/pdf", $"Nomina_{id}.pdf");
        }

        [HttpPost]
        public async Task<IActionResult> CambiarEstado(int id, string nuevoEstado)
        {
            // Asegúrate de que las llaves estén bien cerradas
            return RedirectToAction("Detalle", new { id });
        }

        // --- FIN ---


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var nomina = await _context.NominasCabecera.FindAsync(id);
            if (nomina != null) { nomina.Activo = false; await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Estadisticas()
        {
            // Lógica original de tus amigos
            return Ok(new { });
        }
    }
}