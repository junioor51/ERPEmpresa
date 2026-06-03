using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;
using MailKit.Net.Smtp;
using MimeKit;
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

        // ✅ MÉTODO CORREGIDO (sin parámetro usuario)
        public async Task<NominaCabecera> ProcesarNomina(DateTime periodoInicio, DateTime periodoFin)
        {
            // Validar que no exista una nómina para el mismo período
            var existe = await _context.NominasCabecera
                .AnyAsync(n => n.PeriodoInicio == periodoInicio && n.PeriodoFin == periodoFin && n.Activo);

            if (existe)
                throw new Exception("Ya existe una nómina procesada para este período");

            // Crear cabecera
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

            // Obtener empleados activos
            var empleados = await _context.Empleados
                .Where(e => e.Activo)
                .ToListAsync();

            decimal totalPercepcionesGlobal = 0;
            decimal totalDeduccionesGlobal = 0;

            foreach (var emp in empleados)
            {
                int diasPeriodo = (periodoFin - periodoInicio).Days + 1;
                decimal salarioProporcional = (emp.SalarioBase / 30) * diasPeriodo;

                // Calcular percepciones (solo salario base por ahora)
                decimal percepciones = salarioProporcional;

                // Calcular deducciones (simplificado)
                decimal deducciones = await CalcularDeducciones(emp.SalarioBase);

                // Validación 5: TotalNeto debe ser mayor que cero
                decimal totalNeto = percepciones - deducciones;
                if (totalNeto <= 0)
                    throw new Exception($"El neto calculado para el empleado {emp.EmpleadoID} es cero o negativo. Verifique el salario base y las deducciones.");

                var detalle = new NominaDetalle
                {
                    NominaID = cabecera.NominaID,
                    EmpleadoID = emp.EmpleadoID,
                    SalarioBasePeriodo = salarioProporcional,
                    DiasTrabajados = diasPeriodo,
                    TotalPercepciones = percepciones,
                    TotalDeducciones = deducciones,
                    TotalNeto = totalNeto,
                    Activo = true
                };
                _context.NominasDetalle.Add(detalle);

                totalPercepcionesGlobal += percepciones;
                totalDeduccionesGlobal += deducciones;
            }

            cabecera.TotalPercepciones = totalPercepcionesGlobal;
            cabecera.TotalDeducciones = totalDeduccionesGlobal;
            cabecera.TotalNeto = totalPercepcionesGlobal - totalDeduccionesGlobal;

            await _context.SaveChangesAsync();
            return cabecera;
        }

        private async Task<decimal> CalcularDeducciones(decimal salarioBase)
        {
            // Simplificado: 10% AFP, 5% impuesto (ejemplo)
            decimal afp = salarioBase * 0.10m;
            decimal impuesto = salarioBase * 0.05m;
            return await Task.FromResult(afp + impuesto);
        }

        public async Task<byte[]> ExportarExcel(int nominaId)
        {
            var nomina = await _context.NominasCabecera
                .Include(n => n.Detalles)
                    .ThenInclude(d => d.Empleado)
                .FirstOrDefaultAsync(n =>
                    n.NominaID == nominaId &&
                    n.Activo);

            if (nomina == null)
                throw new Exception("La nómina no existe.");

            if (nomina.Detalles == null || !nomina.Detalles.Any())
                throw new Exception("La nómina no tiene registros para exportar.");

            try
            {
                using var workbook = new XLWorkbook();

                var ws = workbook.Worksheets.Add("Nomina");

                // Título
                ws.Cell("A1").Value = "REPORTE DE NÓMINA";
                ws.Range("A1:E1").Merge();
                ws.Cell("A1").Style.Font.Bold = true;
                ws.Cell("A1").Style.Font.FontSize = 16;

                // Período
                ws.Cell("A2").Value = "Período:";
                ws.Cell("B2").Value =
                    $"{nomina.PeriodoInicio:dd/MM/yyyy} - {nomina.PeriodoFin:dd/MM/yyyy}";

                // Encabezados
                ws.Cell("A4").Value = "Empleado";
                ws.Cell("B4").Value = "Días";
                ws.Cell("C4").Value = "Percepciones";
                ws.Cell("D4").Value = "Deducciones";
                ws.Cell("E4").Value = "Neto";

                var encabezado = ws.Range("A4:E4");

                encabezado.Style.Font.Bold = true;
                encabezado.Style.Fill.BackgroundColor = XLColor.LightGray;

                int fila = 5;

                foreach (var detalle in nomina.Detalles.OrderBy(x => x.EmpleadoID))
                {
                    string nombreCompleto =
                        $"{detalle.Empleado?.Nombres} " +
                        $"{detalle.Empleado?.ApellidoPaterno}";

                    ws.Cell(fila, 1).Value = nombreCompleto;
                    ws.Cell(fila, 2).Value = detalle.DiasTrabajados;
                    ws.Cell(fila, 3).Value = detalle.TotalPercepciones;
                    ws.Cell(fila, 4).Value = detalle.TotalDeducciones;
                    ws.Cell(fila, 5).Value = detalle.TotalNeto;

                    ws.Cell(fila, 3).Style.NumberFormat.Format = "#,##0.00";
                    ws.Cell(fila, 4).Style.NumberFormat.Format = "#,##0.00";
                    ws.Cell(fila, 5).Style.NumberFormat.Format = "#,##0.00";

                    fila++;
                }

                // Totales
                ws.Cell(fila + 1, 2).Value = "TOTAL GENERAL";

                ws.Cell(fila + 1, 3).Value = nomina.TotalPercepciones;
                ws.Cell(fila + 1, 4).Value = nomina.TotalDeducciones;
                ws.Cell(fila + 1, 5).Value = nomina.TotalNeto;

                ws.Range(fila + 1, 3, fila + 1, 5)
                    .Style.NumberFormat.Format = "#,##0.00";

                ws.Row(fila + 1).Style.Font.Bold = true;

                // Bordes
                ws.Range(4, 1, fila, 5).Style.Border.OutsideBorder =
                    XLBorderStyleValues.Thin;

                ws.Range(4, 1, fila, 5).Style.Border.InsideBorder =
                    XLBorderStyleValues.Thin;

                ws.Columns().AdjustToContents();

                using var stream = new MemoryStream();

                workbook.SaveAs(stream);

                return stream.ToArray();
            }
            catch (Exception ex)
            {
                throw new Exception(
                    $"Error al exportar Excel: {ex.Message}",
                    ex);
            }
        }

        public async Task<byte[]> ExportarPDF(int nominaId)
        {
            // Implementación básica - retorna array vacío por ahora
            return await Task.FromResult(Array.Empty<byte>());
        }

        public async Task EnviarCorreo(int nominaDetalleId, string emailDestino)
        {
            // Implementación básica - solo simula el envío
            await Task.CompletedTask;
        }
    }
}