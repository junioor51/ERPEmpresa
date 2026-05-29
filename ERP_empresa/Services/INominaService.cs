using System;
using System.Threading.Tasks;
using ErpEmpresa.Models;

namespace ErpEmpresa.Services
{
    public interface INominaService
    {
        Task<NominaCabecera> ProcesarNomina(DateTime periodoInicio, DateTime periodoFin);
        Task<byte[]> ExportarExcel(int nominaId);
        Task<byte[]> ExportarPDF(int nominaId);
        Task EnviarCorreo(int nominaDetalleId, string emailDestino);
    }
}