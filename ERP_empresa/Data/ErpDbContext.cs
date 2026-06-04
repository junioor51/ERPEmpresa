using ERP_empresa.Models;
using Microsoft.EntityFrameworkCore;

namespace ERP_empresa.Data
{
    public class ErpDbContext : DbContext
    {
        public ErpDbContext(DbContextOptions<ErpDbContext> options) : base(options) { }

        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Departamento> Departamentos { get; set; }
        public DbSet<Puesto> Puestos { get; set; }
        public DbSet<TipoContrato> TiposContrato { get; set; }
        public DbSet<Banco> Bancos { get; set; }
        public DbSet<TipoCuentaBancaria> TiposCuentaBancaria { get; set; }
        public DbSet<Objetivo> Objetivos { get; set; }
        public DbSet<TipoObjetivo> TiposObjetivo { get; set; }
        public DbSet<NominaCabecera> NominasCabecera { get; set; }
        public DbSet<NominaDetalle> NominasDetalle { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Objetivo>()
                .Property(o => o.PorcentajeCumplimiento)
                .ValueGeneratedOnAddOrUpdate();

            base.OnModelCreating(modelBuilder);
        }
    }
}