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

                var detalle = new NominaDetalle
                {
                    NominaID = cabecera.NominaID,
                    EmpleadoID = emp.EmpleadoID,
                    SalarioBasePeriodo = salarioProporcional,
                    DiasTrabajados = diasPeriodo,
                    TotalPercepciones = percepciones,
                    TotalDeducciones = deducciones,
                    TotalNeto = percepciones - deducciones,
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
                .FirstOrDefaultAsync(n => n.NominaID == nominaId && n.Activo);

            if (nomina == null)
                throw new Exception("Nómina no encontrada");

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Nómina");

                worksheet.Cell(1, 1).Value = "Período";
                worksheet.Cell(1, 2).Value = $"{nomina.PeriodoInicio:dd/MM/yyyy} - {nomina.PeriodoFin:dd/MM/yyyy}";

                worksheet.Cell(3, 1).Value = "Empleado";
                worksheet.Cell(3, 2).Value = "Días";
                worksheet.Cell(3, 3).Value = "Percepciones";
                worksheet.Cell(3, 4).Value = "Deducciones";
                worksheet.Cell(3, 5).Value = "Neto";

                int row = 4;
                foreach (var detalle in nomina.Detalles)
                {
                    worksheet.Cell(row, 1).Value = detalle.Empleado?.Nombres + " " + detalle.Empleado?.ApellidoPaterno;
                    worksheet.Cell(row, 2).Value = detalle.DiasTrabajados;
                    worksheet.Cell(row, 3).Value = detalle.TotalPercepciones;
                    worksheet.Cell(row, 4).Value = detalle.TotalDeducciones;
                    worksheet.Cell(row, 5).Value = detalle.TotalNeto;
                    row++;
                }

                worksheet.Cell(row + 1, 3).Value = "TOTALES:";
                worksheet.Cell(row + 1, 4).Value = nomina.TotalDeducciones;
                worksheet.Cell(row + 1, 5).Value = nomina.TotalNeto;

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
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