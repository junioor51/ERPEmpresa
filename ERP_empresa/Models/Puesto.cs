using System.ComponentModel.DataAnnotations;

namespace ERP_empresa.Models
{
    public class Puesto
    {
        [Key]
        public int PuestoID { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
    }
}