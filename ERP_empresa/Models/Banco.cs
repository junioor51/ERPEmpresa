using System.ComponentModel.DataAnnotations;

namespace ErpEmpresa.Models
{
    public class Banco
    {
        [Key]
        public int BancoID { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
    }
}