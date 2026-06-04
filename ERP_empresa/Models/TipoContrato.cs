using System.ComponentModel.DataAnnotations;

namespace ERP_empresa.Models
{
    public class TipoContrato
    {
        [Key]
        public int TipoContratoID { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
    }
}