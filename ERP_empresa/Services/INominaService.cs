using ErpEmpresa.Models;

public interface INominaService
{
    Task<NominaCabecera> ProcesarNomina(DateTime periodoInicio, DateTime periodoFin);
    Task<byte[]> ExportarExcel(int nominaId);
    Task<byte[]> ExportarPDF(int nominaId);
    // ... otros métodos
}