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

        // GET: Nomina/Index
        public async Task<IActionResult> Index()
        {
            var nominas = await _context.NominasCabecera
                .Where(n => n.Activo)
                .OrderByDescending(n => n.PeriodoFin)
                .ToListAsync();

            return View(nominas);
        }

        // GET: Nomina/Procesar
        public async Task<IActionResult> Procesar()
        {
            ViewBag.Empleados = await _context.Empleados.Where(e => e.Activo).ToListAsync();
            return View();
        }

        // POST: Nomina/Procesar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Procesar(DateTime periodoInicio, DateTime periodoFin)
        {
            // Validación 1: periodoFin no puede ser menor que periodoInicio
            if (periodoInicio >= periodoFin)
            {
                ModelState.AddModelError("", "La fecha de inicio debe ser menor que la fecha de fin");
                ViewBag.Empleados = await _context.Empleados.Where(e => e.Activo).ToListAsync();
                return View();
            }

            // Validación 2: El período no puede exceder 31 días
            int diasPeriodo = (periodoFin - periodoInicio).Days + 1;
            if (diasPeriodo > 31)
            {
                ModelState.AddModelError("", "El período no puede exceder 31 días");
                ViewBag.Empleados = await _context.Empleados.Where(e => e.Activo).ToListAsync();
                return View();
            }

            // Validación 3: Verificar períodos superpuestos
            var superpuesto = await _context.NominasCabecera
                .AnyAsync(n => n.Activo &&
                               periodoInicio <= n.PeriodoFin &&
                               periodoFin >= n.PeriodoInicio);

            if (superpuesto)
            {
                ModelState.AddModelError("", "Ya existe una nómina procesada para este período");
                ViewBag.Empleados = await _context.Empleados.Where(e => e.Activo).ToListAsync();
                return View();
            }

            // Validación 4: Verificar que existan empleados activos
            var hayEmpleados = await _context.Empleados.AnyAsync(e => e.Activo);
            if (!hayEmpleados)
            {
                ModelState.AddModelError("", "No existen empleados activos para procesar la nómina");
                ViewBag.Empleados = await _context.Empleados.Where(e => e.Activo).ToListAsync();
                return View();
            }

            var nomina = await _nominaService.ProcesarNomina(periodoInicio, periodoFin);

            TempData["Success"] = $"Nómina procesada exitosamente. ID: {nomina.NominaID}";
            return RedirectToAction("Detalle", new { id = nomina.NominaID });
        }

        // GET: Nomina/Detalle/{id}
        public async Task<IActionResult> Detalle(int id)
        {
            var nomina = await _context.NominasCabecera
                .Include(n => n.Detalles)
                    .ThenInclude(d => d.Empleado)
                .FirstOrDefaultAsync(n => n.NominaID == id && n.Activo);

            if (nomina == null)
            {
                return NotFound();
            }

            return View(nomina);
        }

        // POST: Nomina/CambiarEstado/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id, string nuevoEstado)
        {
            var nomina = await _context.NominasCabecera.FindAsync(id);
            if (nomina == null)
            {
                return NotFound();
            }

            nomina.Estado = nuevoEstado;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Estado de nómina cambiado a {nuevoEstado}";
            return RedirectToAction("Detalle", new { id });
        }

        // GET: Nomina/ExportarExcel/{id}
        public async Task<IActionResult> ExportarExcel(int id)
        {
            var bytes = await _nominaService.ExportarExcel(id);
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Nomina_{id}_{DateTime.Now:yyyyMMdd}.xlsx");
        }

        // GET: Nomina/ExportarPDF/{id}
        public async Task<IActionResult> ExportarPDF(int id)
        {
            var bytes = await _nominaService.ExportarPDF(id);
            if (bytes == null || bytes.Length == 0)
            {
                TempData["Error"] = "No se pudo generar el PDF";
                return RedirectToAction("Detalle", new { id });
            }
            return File(bytes, "application/pdf", $"Nomina_{id}_{DateTime.Now:yyyyMMdd}.pdf");
        }

        // POST: Nomina/EnviarCorreo
        [HttpPost]
        public async Task<IActionResult> EnviarCorreo(int nominaDetalleId, string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return Json(new { success = false, message = "El correo electrónico es requerido" });
            }

            try
            {
                await _nominaService.EnviarCorreo(nominaDetalleId, email);
                return Json(new { success = true, message = "Correo enviado exitosamente" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error al enviar correo: {ex.Message}" });
            }
        }

        // GET: Nomina/ObtenerDetallePorEmpleado
        [HttpGet]
        public async Task<IActionResult> ObtenerDetallePorEmpleado(int nominaId, int empleadoId)
        {
            var detalle = await _context.NominasDetalle
                .Include(d => d.Empleado)
                .FirstOrDefaultAsync(d => d.NominaID == nominaId && d.EmpleadoID == empleadoId && d.Activo);

            if (detalle == null)
            {
                return NotFound();
            }

            return Ok(new
            {
                detalleId = detalle.NominaDetalleID,
                email = detalle.Empleado?.EmailCorporativo ?? "",
                empleadoNombre = detalle.Empleado != null ? detalle.Empleado.Nombres + " " + detalle.Empleado.ApellidoPaterno : ""
            });
        }

        // POST: Nomina/Eliminar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var nomina = await _context.NominasCabecera.FindAsync(id);
            if (nomina == null)
            {
                return NotFound();
            }

            nomina.Activo = false;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Nómina eliminada exitosamente";
            return RedirectToAction(nameof(Index));
        }

        // GET: Nomina/Estadisticas
        [HttpGet]
        public async Task<IActionResult> Estadisticas()
        {
            var ultimasNominas = await _context.NominasCabecera
                .Where(n => n.Activo)
                .OrderByDescending(n => n.PeriodoFin)
                .Take(6)
                .ToListAsync();

            var totalPagado = ultimasNominas.Sum(n => n.TotalNeto);
            var promedioPorNomina = ultimasNominas.Any() ? ultimasNominas.Average(n => n.TotalNeto) : 0;

            return Ok(new
            {
                totalNominas = ultimasNominas.Count,
                totalPagado = totalPagado,
                promedioPorNomina = promedioPorNomina,
                ultimaNomina = ultimasNominas.FirstOrDefault()?.PeriodoFin
            });
        }
    }
}