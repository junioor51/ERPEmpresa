using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP_empresa.Models
{
    [Table("TiposCuentaBancaria")]
    public class TipoCuentaBancaria
    {
        [Key]
        public int TipoCuentaID { get; set; }

        [Required]
        [StringLength(50)]
        public string Nombre { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;
    }
}