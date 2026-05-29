using System.ComponentModel.DataAnnotations;

namespace ErpEmpresa.Models
{
    public class TipoObjetivo
    {
        [Key]
        public int TipoObjetivoID { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
    }
}