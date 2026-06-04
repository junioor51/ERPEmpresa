using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP_empresa.Models
{
    [Table("Objetivos")]
    public class Objetivo
    {
        [Key]
        public int ObjetivoID { get; set; }

        [Required]
        public int TipoObjetivoID { get; set; }

        [ForeignKey("TipoObjetivoID")]
        public virtual TipoObjetivo? TipoObjetivo { get; set; }

        public int? EmpleadoID { get; set; }

        [ForeignKey("EmpleadoID")]
        public virtual Empleado? Empleado { get; set; }

        public int? DepartamentoID { get; set; }

        [ForeignKey("DepartamentoID")]
        public virtual Departamento? Departamento { get; set; }

        [Required]
        [StringLength(255)]
        public string NombreObjetivo { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Descripcion { get; set; }  // ✅ Sin acento

        [Required]
        public string Meta { get; set; } = string.Empty;

        [StringLength(50)]
        public string? UnidadMedida { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ValorMeta { get; set; } = 1;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ValorActual { get; set; } = 0;

        public decimal PorcentajeCumplimiento { get; private set; }

        [Required]
        public DateTime FechaInicio { get; set; }

        [Required]
        public DateTime FechaFin { get; set; }

        public bool Activo { get; set; } = true;
    }
}