using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP_empresa.Models
{
    [Table("NominaCabecera")]
    public class NominaCabecera
    {
        [Key]
        public int NominaID { get; set; }

        [Required]
        public DateTime PeriodoInicio { get; set; }

        [Required]
        public DateTime PeriodoFin { get; set; }

        public DateTime FechaProcesamiento { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPercepciones { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalDeducciones { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalNeto { get; set; } = 0;

        [Required]
        public string Estado { get; set; } = "Procesada";

        public bool Activo { get; set; } = true;

        public virtual ICollection<NominaDetalle>? Detalles { get; set; }
    }
}