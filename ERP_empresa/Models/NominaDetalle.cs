using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP_empresa.Models
{
    [Table("NominaDetalle")]
    public class NominaDetalle
    {
        [Key]
        public int NominaDetalleID { get; set; }

        [Required]
        public int NominaID { get; set; }

        [ForeignKey("NominaID")]
        public virtual NominaCabecera? Nomina { get; set; }

        [Required]
        public int EmpleadoID { get; set; }

        [ForeignKey("EmpleadoID")]
        public virtual Empleado? Empleado { get; set; }

        // ✅ AGREGAR ESTA PROPIEDAD
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal SalarioBasePeriodo { get; set; }

        [Required]
        public int DiasTrabajados { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPercepciones { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalDeducciones { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalNeto { get; set; }

        public bool Activo { get; set; } = true;
    }
}