using System;
using System.Threading.Tasks;
using ERP_empresa.Models;

namespace ERP_empresa.Services
{
    public interface INominaService
    {
        Task<NominaCabecera> ProcesarNomina(DateTime periodoInicio, DateTime periodoFin);
        Task<byte[]> ExportarExcel(int nominaId);
        Task<byte[]> ExportarPDF(int nominaId);
        Task EnviarCorreo(int nominaDetalleId, string emailDestino);
    }
}