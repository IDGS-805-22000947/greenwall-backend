using GreenWall.Api.Entidades;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GreenWall.Api.Data
{
    public class ApplicationDbContext : IdentityDbContext<Usuario>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Material> Materiales { get; set; }
        public DbSet<Cotizacion> Cotizaciones { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<ProductoMaterial> ProductoMateriales { get; set; }
        public DbSet<MovimientoInventario> MovimientosInventario { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Definir llave primaria compuesta para la tabla intermedia
            builder.Entity<ProductoMaterial>()
                .HasKey(pm => new { pm.ProductoId, pm.MaterialId });

            // Configurar relaciones
            builder.Entity<ProductoMaterial>()
                .HasOne(pm => pm.Producto)
                .WithMany(p => p.ProductoMateriales)
                .HasForeignKey(pm => pm.ProductoId);

            builder.Entity<ProductoMaterial>()
                .HasOne(pm => pm.Material)
                .WithMany() // Un material puede estar en muchos productos
                .HasForeignKey(pm => pm.MaterialId);
        }
    }
}