using CuentasPorPagar.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CuentasPorPagar.Data
{
    public class ContextBD : DbContext 
    {
        public ContextBD(DbContextOptions<ContextBD>options): base(options)
        {
        }
        public virtual DbSet<Proveedores> Proveedores { get; set; }
        public virtual DbSet<Facturas> Facturas { get; set; }
        public virtual DbSet<FacturaDetalle> FacturaDetalle { get; set; }
        public virtual DbSet<Pagos> pagos{ get; set; }
        public virtual DbSet<Devoluciones> devoluciones { get; set; }
        public virtual DbSet<Transacciones> transacciones { get; set; }
        public virtual DbSet<ProveedorDetalle> ProveedorDetalle { get; set; }

        public virtual DbSet<Aprovaciones> Aprovaciones { get; set; }
        public virtual DbSet<Usuarios> Usuario { get; set; }
        public virtual DbSet<CierrePeriodo> CierresPeriodo { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ProveedorDetalle>()
                .HasOne(p => p.Pago)
                .WithMany()
                .HasForeignKey(p => p.PagoId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CierrePeriodo>()
                .HasOne(c => c.Usuario)
                .WithMany()
                .HasForeignKey(c => c.UsuarioId)
                .OnDelete(DeleteBehavior.NoAction);
        }

    }
}
