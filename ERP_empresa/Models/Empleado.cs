using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP_empresa.Models
{
    [Table("Empleados")]
    public class Empleado
    {
        [Key]
        public int EmpleadoID { get; set; }

        // Datos personales
        [Required(ErrorMessage = "Número de empleado es obligatorio")]
        [StringLength(20, MinimumLength = 3)]
        public string NumeroEmpleado { get; set; } = string.Empty;

        [Required(ErrorMessage = "DNI es obligatorio")]
        [StringLength(8, MinimumLength = 8)]
        [RegularExpression(@"^[0-9]{8}$", ErrorMessage = "DNI debe tener 8 dígitos")]
        public string DNI { get; set; } = string.Empty;

        [StringLength(11)]
        [RegularExpression(@"^[0-9]{11}$", ErrorMessage = "RUC debe tener 11 dígitos")]
        public string? RUC { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombres { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ApellidoPaterno { get; set; } = string.Empty;

        [StringLength(100)]
        public string? ApellidoMaterno { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaNacimiento { get; set; }

        [Required]
        [RegularExpression(@"^[MFO]$")]
        public string Genero { get; set; } = string.Empty;

        [Required]
        public string EstadoCivil { get; set; } = string.Empty;

        // Contacto
        [Required]
        [EmailAddress]
        public string EmailPersonal { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string EmailCorporativo { get; set; } = string.Empty;

        [Required]
        [Phone]
        [StringLength(9)]
        public string TelefonoPersonal { get; set; } = string.Empty;

        [Phone]
        [StringLength(9)]
        public string? TelefonoOficina { get; set; }

        // Dirección (simplificada)
        [Required]
        public string Direccion { get; set; } = string.Empty;

        [Required]
        public string Distrito { get; set; } = string.Empty;

        [Required]
        public string Provincia { get; set; } = string.Empty;

        [Required]
        public string DepartamentoPeru { get; set; } = string.Empty;

        // Datos bancarios
        [Required]
        public int BancoID { get; set; }

        [ForeignKey("BancoID")]
        public virtual Banco? Banco { get; set; }

        [Required]
        public int TipoCuentaID { get; set; }

        [ForeignKey("TipoCuentaID")]
        public virtual TipoCuentaBancaria? TipoCuenta { get; set; }

        [Required]
        [StringLength(30)]
        public string NumeroCuenta { get; set; } = string.Empty;

        [StringLength(20)]
        public string? CCI { get; set; }

        // Datos contractuales
        [Required]
        public DateTime FechaIngreso { get; set; }

        [Required]
        public int TipoContratoID { get; set; }

        [ForeignKey("TipoContratoID")]
        public virtual TipoContrato? TipoContrato { get; set; }

        [Required]
        public int PuestoID { get; set; }

        [ForeignKey("PuestoID")]
        public virtual Puesto? Puesto { get; set; }

        [Required]
        public int DepartamentoID { get; set; }

        [ForeignKey("DepartamentoID")]
        public virtual Departamento? Departamento { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal SalarioBase { get; set; }

        [Required]
        public string SistemaPension { get; set; } = "AFP";

        [StringLength(50)]
        public string? AFP { get; set; }

        public bool Activo { get; set; } = true;
    }
}