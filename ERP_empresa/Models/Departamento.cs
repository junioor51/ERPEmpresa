using System.ComponentModel.DataAnnotations;

namespace ERP_empresa.Models

{
    public class Departamento
    {
        [Key]
        public int DepartamentoID { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
    }
}