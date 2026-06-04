using System.Collections.Generic;
using System.Threading.Tasks;
using ERP_empresa.Models;

namespace ERP_empresa.Services
{
    public interface IEmpleadoService
    {
        Task<List<Empleado>> GetAllAsync();
        Task<Empleado> GetByIdAsync(int id);
        Task<Empleado> CreateAsync(Empleado empleado, string usuario);
        Task UpdateAsync(Empleado empleado, string usuario);
        Task DeleteAsync(int id, string usuario);
        Task<bool> ExisteNumeroEmpleadoAsync(string numero, int? idExcluir = null);
        Task<bool> ExisteEmailCorporativoAsync(string email, int? idExcluir = null);
    }
}