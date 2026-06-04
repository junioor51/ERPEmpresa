using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ERP_empresa.Data;
using ERP_empresa.Models;

namespace ERP_empresa.Services
{
    public class EmpleadoService : IEmpleadoService
    {
        private readonly ErpDbContext _context;

        public EmpleadoService(ErpDbContext context)
        {
            _context = context;
        }

        public async Task<List<Empleado>> GetAllAsync()
        {
            return await _context.Empleados
                .Include(e => e.Puesto)
                .Include(e => e.Departamento)
                .Include(e => e.Banco)
                .Include(e => e.TipoCuenta)
                .Include(e => e.TipoContrato)
                .Where(e => e.Activo)
                .OrderBy(e => e.ApellidoPaterno)
                .ToListAsync();
        }

        public async Task<Empleado> GetByIdAsync(int id)
        {
            return await _context.Empleados
                .Include(e => e.Puesto)
                .Include(e => e.Departamento)
                .Include(e => e.Banco)
                .Include(e => e.TipoCuenta)
                .Include(e => e.TipoContrato)
                .FirstOrDefaultAsync(e => e.EmpleadoID == id && e.Activo);
        }

        public async Task<Empleado> CreateAsync(Empleado empleado, string usuario)
        {
            empleado.Activo = true;
            _context.Empleados.Add(empleado);
            await _context.SaveChangesAsync();
            return empleado;
        }

        public async Task UpdateAsync(Empleado empleado, string usuario)
        {
            var existing = await _context.Empleados.FindAsync(empleado.EmpleadoID);
            if (existing == null)
                throw new Exception("Empleado no encontrado");

            existing.NumeroEmpleado = empleado.NumeroEmpleado;
            existing.DNI = empleado.DNI;
            existing.RUC = empleado.RUC;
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
            existing.CCI = empleado.CCI;
            existing.FechaIngreso = empleado.FechaIngreso;
            existing.TipoContratoID = empleado.TipoContratoID;
            existing.PuestoID = empleado.PuestoID;
            existing.DepartamentoID = empleado.DepartamentoID;
            existing.SalarioBase = empleado.SalarioBase;
            existing.SistemaPension = empleado.SistemaPension;
            existing.AFP = empleado.AFP;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id, string usuario)
        {
            var empleado = await _context.Empleados.FindAsync(id);
            if (empleado != null)
            {
                empleado.Activo = false;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExisteNumeroEmpleadoAsync(string numero, int? idExcluir = null)
        {
            return await _context.Empleados.AnyAsync(e =>
                e.NumeroEmpleado == numero &&
                e.EmpleadoID != idExcluir &&
                e.Activo);
        }

        public async Task<bool> ExisteEmailCorporativoAsync(string email, int? idExcluir = null)
        {
            return await _context.Empleados.AnyAsync(e =>
                e.EmailCorporativo == email &&
                e.EmpleadoID != idExcluir &&
                e.Activo);
        }
    }
}