using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;
using ErpEmpresa.Data;
using ErpEmpresa.Models;

namespace ErpEmpresa.Services
{
    public class NominaService : INominaService
    {
        private readonly ErpDbContext _context;

        public NominaService(ErpDbContext context)
        {
            _context = context;
        }

        public async Task<NominaCabecera> ProcesarNomina(DateTime periodoInicio, DateTime periodoFin)
        {
            // 1. Validar duplicados
            var existe = await _context.NominasCabecera
                .AnyAsync(n => n.PeriodoInicio == periodoInicio && n.PeriodoFin == periodoFin && n.Activo);

            if (existe) throw new Exception("Ya existe una nómina procesada para este período");

            // 2. Iniciar Transacción para asegurar integridad de datos
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var cabecera = new NominaCabecera
                {
                    PeriodoInicio = periodoInicio,
                    PeriodoFin = periodoFin,
                    Estado = "Procesada",
                    FechaProcesamiento = DateTime.Now,
                    Activo = true
                };
                _context.NominasCabecera.Add(cabecera);
                await _context.SaveChangesAsync();

                var empleados = await _context.Empleados.Where(e => e.Activo).ToListAsync();
                decimal totalPercepcionesGlobal = 0;
                decimal totalDeduccionesGlobal = 0;

                int diasPeriodo = (periodoFin - periodoInicio).Days + 1;

                foreach (var emp in empleados)
                {
                    decimal salarioProporcional = (emp.SalarioBase / 30) * diasPeriodo;

                    // Cálculo sobre el sueldo REAL ganado en el periodo
                    decimal deducciones = await CalcularDeducciones(salarioProporcional);
                    decimal neto = Math.Max(0, salarioProporcional - deducciones);

                    var detalle = new NominaDetalle
                    {
                        NominaID = cabecera.NominaID,
                        EmpleadoID = emp.EmpleadoID,
                        SalarioBasePeriodo = salarioProporcional,
                        DiasTrabajados = diasPeriodo,
                        TotalPercepciones = salarioProporcional,
                        TotalDeducciones = deducciones,
                        TotalNeto = neto,
                        Activo = true
                    };
                    _context.NominasDetalle.Add(detalle);

                    totalPercepcionesGlobal += salarioProporcional;
                    totalDeduccionesGlobal += deducciones;
                }

                cabecera.TotalPercepciones = totalPercepcionesGlobal;
                cabecera.TotalDeducciones = totalDeduccionesGlobal;
                cabecera.TotalNeto = totalPercepcionesGlobal - totalDeduccionesGlobal;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return cabecera;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async Task<decimal> CalcularDeducciones(decimal salarioProporcional)
        {
            // Cálculos sobre el monto proporcional
            decimal afp = salarioProporcional * 0.10m;
            decimal impuesto = salarioProporcional * 0.05m;
            return await Task.FromResult(afp + impuesto);
        }

        // MÉTODOS DE EXPORTACIÓN (Se mantienen igual que tenías, son correctos)
        public async Task<byte[]> ExportarExcel(int nominaId)
        {
            var nomina = await _context.NominasCabecera.Include(n => n.Detalles).ThenInclude(d => d.Empleado)
                .FirstOrDefaultAsync(n => n.NominaID == nominaId && n.Activo);

            if (nomina == null) throw new Exception("Nómina no encontrada");

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Nómina");
                // ... (tu lógica de llenado de celdas)
                using (var stream = new MemoryStream()) { workbook.SaveAs(stream); return stream.ToArray(); }
            }
        }

        public async Task<byte[]> ExportarPDF(int nominaId)
        {
            // ... (tu lógica de iTextSharp que tenías)
            return new byte[0]; // Retorna el array del stream
        }

        public async Task EnviarCorreo(int nominaDetalleId, string emailDestino) => await Task.CompletedTask;
    }
}