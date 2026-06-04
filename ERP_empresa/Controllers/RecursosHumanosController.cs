using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ERP_empresa.Data;
using ERP_empresa.Models;

// Namespace and using directives standardized to ERP_empresa
namespace ERP_empresa.Controllers
{
    public class RecursosHumanosController : Controller
    {
        private readonly ErpDbContext _context;

        public RecursosHumanosController(ErpDbContext context)
        {
            _context = context;
        }

        // ============================================
        // VISTA PRINCIPAL
        // ============================================

        public async Task<IActionResult> Index()
        {
            var empleados = await _context.Empleados
                .Include(e => e.Puesto)
                .Include(e => e.Departamento)
                .Include(e => e.Banco)
                .Include(e => e.TipoCuenta)
                .Include(e => e.TipoContrato)
                .Where(e => e.Activo)
                .OrderBy(e => e.ApellidoPaterno)
                .ToListAsync();

            var objetivos = await _context.Objetivos
                .Include(o => o.Empleado)
                .Include(o => o.Departamento)
                .Include(o => o.TipoObjetivo)
                .Where(o => o.Activo)
                .ToListAsync();

            ViewBag.Empleados = empleados;
            ViewBag.Objetivos = objetivos;

            return View();
        }

        // ============================================
        // CRUD EMPLEADOS
        // ============================================

        // GET: Create
        public async Task<IActionResult> Create()
        {
            await CargarCatalogos();
            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Empleado empleado)
        {
            // Validar DNI único
            var existeDNI = await _context.Empleados.AnyAsync(e => e.DNI == empleado.DNI && e.Activo);
            if (existeDNI)
            {
                ModelState.AddModelError("DNI", "Ya existe un empleado con este DNI");
                await CargarCatalogos();
                return View(empleado);
            }

            // Validar número de empleado único
            var existeNumero = await _context.Empleados.AnyAsync(e => e.NumeroEmpleado == empleado.NumeroEmpleado && e.Activo);
            if (existeNumero)
            {
                ModelState.AddModelError("NumeroEmpleado", "El número de empleado ya existe");
                await CargarCatalogos();
                return View(empleado);
            }

            // Validar email corporativo único
            var existeEmail = await _context.Empleados.AnyAsync(e => e.EmailCorporativo == empleado.EmailCorporativo && e.Activo);
            if (existeEmail)
            {
                ModelState.AddModelError("EmailCorporativo", "Ya existe un empleado con este email corporativo");
                await CargarCatalogos();
                return View(empleado);
            }

            if (ModelState.IsValid)
            {
                empleado.Activo = true;
                _context.Empleados.Add(empleado);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Empleado creado exitosamente";
                return RedirectToAction(nameof(Index));
            }

            await CargarCatalogos();
            return View(empleado);
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int id)
        {
            var empleado = await _context.Empleados
                .Include(e => e.Puesto)
                .Include(e => e.Departamento)
                .Include(e => e.Banco)
                .Include(e => e.TipoCuenta)
                .Include(e => e.TipoContrato)
                .FirstOrDefaultAsync(e => e.EmpleadoID == id && e.Activo);

            if (empleado == null)
            {
                TempData["Error"] = "Empleado no encontrado";
                return RedirectToAction(nameof(Index));
            }

            await CargarCatalogos();
            return View(empleado);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Empleado empleado)
        {
            if (id != empleado.EmpleadoID)
            {
                return NotFound();
            }

            // Validar DNI único (excluyendo el actual)
            var existeDNI = await _context.Empleados.AnyAsync(e => e.DNI == empleado.DNI && e.EmpleadoID != id && e.Activo);
            if (existeDNI)
            {
                ModelState.AddModelError("DNI", "Ya existe un empleado con este DNI");
                await CargarCatalogos();
                return View(empleado);
            }

            // Validar número de empleado único (excluyendo el actual)
            var existeNumero = await _context.Empleados.AnyAsync(e => e.NumeroEmpleado == empleado.NumeroEmpleado && e.EmpleadoID != id && e.Activo);
            if (existeNumero)
            {
                ModelState.AddModelError("NumeroEmpleado", "El número de empleado ya existe");
                await CargarCatalogos();
                return View(empleado);
            }

            // Validar email corporativo único (excluyendo el actual)
            var existeEmail = await _context.Empleados.AnyAsync(e => e.EmailCorporativo == empleado.EmailCorporativo && e.EmpleadoID != id && e.Activo);
            if (existeEmail)
            {
                ModelState.AddModelError("EmailCorporativo", "Ya existe un empleado con este email corporativo");
                await CargarCatalogos();
                return View(empleado);
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existing = await _context.Empleados.FindAsync(id);
                    if (existing == null)
                    {
                        TempData["Error"] = "Empleado no encontrado";
                        return RedirectToAction(nameof(Index));
                    }

                    // Actualizar propiedades
                    existing.NumeroEmpleado = empleado.NumeroEmpleado;
                    existing.DNI = empleado.DNI;
                    existing.Nombres = empleado.Nombres;
                    existing.ApellidoPaterno = empleado.ApellidoPaterno;
                    existing.ApellidoMaterno = empleado.ApellidoMaterno;
                    existing.FechaNacimiento = empleado.FechaNacimiento;
                    existing.Genero = empleado.Genero;
                    existing.EstadoCivil = empleado.EstadoCivil;
                    existing.EmailPersonal = empleado.EmailPersonal;
                    existing.EmailCorporativo = empleado.EmailCorporativo;
                    existing.TelefonoPersonal = empleado.TelefonoPersonal;
                    existing.TelefonoOficina = empleado.TelefonoOficina;
                    existing.Direccion = empleado.Direccion;
                    existing.Distrito = empleado.Distrito;
                    existing.Provincia = empleado.Provincia;
                    existing.DepartamentoPeru = empleado.DepartamentoPeru;
                    existing.BancoID = empleado.BancoID;
                    existing.TipoCuentaID = empleado.TipoCuentaID;
                    existing.NumeroCuenta = empleado.NumeroCuenta;
                    existing.FechaIngreso = empleado.FechaIngreso;
                    existing.TipoContratoID = empleado.TipoContratoID;
                    existing.PuestoID = empleado.PuestoID;
                    existing.DepartamentoID = empleado.DepartamentoID;
                    existing.SalarioBase = empleado.SalarioBase;
                    existing.SistemaPension = empleado.SistemaPension;

                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Empleado actualizado exitosamente";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Error al actualizar: {ex.Message}";
                    await CargarCatalogos();
                    return View(empleado);
                }
            }

            await CargarCatalogos();
            return View(empleado);
        }

        // POST: Delete (borrado lógico)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var empleado = await _context.Empleados.FindAsync(id);
            if (empleado != null)
            {
                empleado.Activo = false;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Empleado eliminado exitosamente";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Details (Modal)
        public async Task<IActionResult> Details(int id)
        {
            var empleado = await _context.Empleados
                .Include(e => e.Puesto)
                .Include(e => e.Departamento)
                .Include(e => e.Banco)
                .Include(e => e.TipoCuenta)
                .Include(e => e.TipoContrato)
                .FirstOrDefaultAsync(e => e.EmpleadoID == id && e.Activo);

            if (empleado == null)
            {
                return NotFound();
            }

            return PartialView("_DetailsPartial", empleado);
        }

        // ============================================
        // CRUD OBJETIVOS
        // ============================================

        // GET: CreateObjetivo
        public async Task<IActionResult> CreateObjetivo()
        {
            ViewBag.TiposObjetivo = await _context.TiposObjetivo.Where(t => t.Activo).ToListAsync();
            ViewBag.Empleados = await _context.Empleados.Where(e => e.Activo).OrderBy(e => e.Nombres).ToListAsync();
            ViewBag.Departamentos = await _context.Departamentos.Where(d => d.Activo).ToListAsync();
            return View();
        }

        // POST: CreateObjetivo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateObjetivo(Objetivo objetivo)
        {
            // Limpiar valores
            if (objetivo.EmpleadoID == 0) objetivo.EmpleadoID = null;
            if (objetivo.DepartamentoID == 0) objetivo.DepartamentoID = null;

            // Validaciones
            if (objetivo.TipoObjetivoID == 0)
            {
                ModelState.AddModelError("TipoObjetivoID", "Seleccione un tipo de objetivo");
            }

            if (objetivo.TipoObjetivoID == 1 && objetivo.EmpleadoID == null)
            {
                ModelState.AddModelError("EmpleadoID", "Seleccione un empleado");
            }

            if (objetivo.TipoObjetivoID == 2 && objetivo.DepartamentoID == null)
            {
                ModelState.AddModelError("DepartamentoID", "Seleccione un departamento");
            }

            if (string.IsNullOrWhiteSpace(objetivo.NombreObjetivo))
            {
                ModelState.AddModelError("NombreObjetivo", "Ingrese el nombre del objetivo");
            }

            if (string.IsNullOrWhiteSpace(objetivo.Meta))
            {
                ModelState.AddModelError("Meta", "Ingrese la meta");
            }

            if (objetivo.ValorMeta <= 0)
            {
                objetivo.ValorMeta = 1;
            }

            if (ModelState.IsValid)
            {
                objetivo.Activo = true;
                _context.Objetivos.Add(objetivo);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Objetivo creado exitosamente";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.TiposObjetivo = await _context.TiposObjetivo.Where(t => t.Activo).ToListAsync();
            ViewBag.Empleados = await _context.Empleados.Where(e => e.Activo).OrderBy(e => e.Nombres).ToListAsync();
            ViewBag.Departamentos = await _context.Departamentos.Where(d => d.Activo).ToListAsync();

            return View(objetivo);
        }

        // GET: EditObjetivo
        public async Task<IActionResult> EditObjetivo(int id)
        {
            var objetivo = await _context.Objetivos
                .Include(o => o.Empleado)
                .Include(o => o.Departamento)
                .Include(o => o.TipoObjetivo)
                .FirstOrDefaultAsync(o => o.ObjetivoID == id && o.Activo);

            if (objetivo == null)
            {
                TempData["Error"] = "Objetivo no encontrado";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.TiposObjetivo = await _context.TiposObjetivo.Where(t => t.Activo).ToListAsync();
            ViewBag.Empleados = await _context.Empleados.Where(e => e.Activo).OrderBy(e => e.Nombres).ToListAsync();
            ViewBag.Departamentos = await _context.Departamentos.Where(d => d.Activo).ToListAsync();

            return View(objetivo);
        }

        // POST: EditObjetivo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditObjetivo(int id, Objetivo objetivo)
        {
            if (id != objetivo.ObjetivoID) return NotFound();

            if (objetivo.EmpleadoID == 0) objetivo.EmpleadoID = null;
            if (objetivo.DepartamentoID == 0) objetivo.DepartamentoID = null;

            if (objetivo.TipoObjetivoID == 1 && objetivo.EmpleadoID == null)
            {
                ModelState.AddModelError("EmpleadoID", "Seleccione un empleado");
            }

            if (objetivo.TipoObjetivoID == 2 && objetivo.DepartamentoID == null)
            {
                ModelState.AddModelError("DepartamentoID", "Seleccione un departamento");
            }

            if (ModelState.IsValid)
            {
                var existing = await _context.Objetivos.FindAsync(id);
                if (existing == null)
                {
                    TempData["Error"] = "Objetivo no encontrado";
                    return RedirectToAction(nameof(Index));
                }

                existing.TipoObjetivoID = objetivo.TipoObjetivoID;
                existing.EmpleadoID = objetivo.EmpleadoID;
                existing.DepartamentoID = objetivo.DepartamentoID;
                existing.NombreObjetivo = objetivo.NombreObjetivo;
                existing.Meta = objetivo.Meta;
                existing.ValorMeta = objetivo.ValorMeta;
                existing.ValorActual = objetivo.ValorActual;
                existing.FechaInicio = objetivo.FechaInicio;
                existing.FechaFin = objetivo.FechaFin;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Objetivo actualizado exitosamente";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.TiposObjetivo = await _context.TiposObjetivo.Where(t => t.Activo).ToListAsync();
            ViewBag.Empleados = await _context.Empleados.Where(e => e.Activo).OrderBy(e => e.Nombres).ToListAsync();
            ViewBag.Departamentos = await _context.Departamentos.Where(d => d.Activo).ToListAsync();

            return View(objetivo);
        }

        // POST: DeleteObjetivo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteObjetivo(int id)
        {
            var objetivo = await _context.Objetivos.FindAsync(id);
            if (objetivo != null)
            {
                objetivo.Activo = false;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Objetivo eliminado exitosamente";
            }

            return RedirectToAction(nameof(Index));
        }

        // ============================================
        // API PARA DASHBOARD
        // ============================================

        [HttpGet]
        public async Task<IActionResult> CumplimientoPorDepartamento()
        {
            var data = await _context.Objetivos
                .Where(o => o.TipoObjetivoID == 2 && o.Activo && o.DepartamentoID != null)
                .Include(o => o.Departamento)
                .GroupBy(o => o.DepartamentoID)
                .Select(g => new
                {
                    Departamento = g.First().Departamento != null ? g.First().Departamento.Nombre : "Sin Departamento",
                    Promedio = g.Average(x => x.PorcentajeCumplimiento)
                })
                .ToListAsync();

            return Ok(new
            {
                departamentos = data.Select(d => d.Departamento),
                porcentajes = data.Select(d => d.Promedio)
            });
        }

        [HttpGet]
        public async Task<IActionResult> CumplimientoPorEmpleado()
        {
            var data = await _context.Objetivos
                .Where(o => o.TipoObjetivoID == 1 && o.Activo && o.EmpleadoID != null)
                .Include(o => o.Empleado)
                .GroupBy(o => new { o.EmpleadoID, o.Empleado.Nombres, o.Empleado.ApellidoPaterno })
                .Select(g => new
                {
                    Empleado = g.Key.Nombres + " " + g.Key.ApellidoPaterno,
                    Promedio = g.Average(x => x.PorcentajeCumplimiento)
                })
                .Take(10)
                .ToListAsync();

            return Ok(new
            {
                empleados = data.Select(d => d.Empleado),
                porcentajes = data.Select(d => d.Promedio)
            });
        }

        // ============================================
        // PRIVADOS
        // ============================================

        private async Task CargarCatalogos()
        {
            ViewBag.Bancos = await _context.Bancos.Where(b => b.Activo).ToListAsync();
            ViewBag.TiposCuenta = await _context.TiposCuentaBancaria.Where(t => t.Activo).ToListAsync();
            ViewBag.Puestos = await _context.Puestos.Where(p => p.Activo).ToListAsync();
            ViewBag.Departamentos = await _context.Departamentos.Where(d => d.Activo).ToListAsync();
            ViewBag.TiposContrato = await _context.TiposContrato.Where(t => t.Activo).ToListAsync();
        }
    }
}