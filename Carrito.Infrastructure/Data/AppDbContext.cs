using Carrito.Core.Models;
using CarritoDCompras = Carrito.Core.Models.Carrito;
using Microsoft.EntityFrameworkCore;

namespace Carrito.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Rol> Roles { get; set; } = null!;
        public DbSet<Usuario> Usuarios { get; set; } = null!;
        public DbSet<Producto> Productos { get; set; } = null!;
        public DbSet<CarritoDCompras> Carritos { get; set; } = null!;
        public DbSet<CarritoItem> CarritoItems { get; set; } = null!;

        public DbSet<Categoria> Categorias { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Categoria>().HasQueryFilter(c => c.Activo);

            // Dentro de OnModelCreating
            modelBuilder.Entity<Rol>().HasQueryFilter(r => r.Activo);

            // 👇 SEED DATA (Datos iniciales) - Sesión 5
            modelBuilder.Entity<Rol>().HasData(
                new Rol { Id = 1, Nombre = "Cliente" },
                new Rol { Id = 2, Nombre = "Administrador" }
            );

            modelBuilder.Entity<Producto>().HasData(
                new Producto { Id = 1, Nombre = "Television", Precio = 1000.99m, Stock = 100 },
                new Producto { Id = 2, Nombre = "Mantequilla", Precio = 4.99m, Stock = 50 },
                new Producto { Id = 3, Nombre = "Cuaderno", Precio = 15.49m, Stock = 75 },
                new Producto { Id = 4, Nombre = "Pollo Roaster", Precio = 49.49m, Stock = 13 }
            );

            // 👇 FLUENT API: Precisión de decimales para evitar pérdida de dinero.
            modelBuilder.Entity<Producto>()
                .Property(p => p.Precio)
                .HasPrecision(18, 2);

            // 👇 FLUENT API: Relaciones y Borrado en Cascada.
            modelBuilder.Entity<CarritoItem>()
                .HasOne(ci => ci.Carrito)
                .WithMany(c => c.Items)
                .HasForeignKey(ci => ci.CarritoId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CarritoItem>()
                .HasOne(ci => ci.Producto)
                .WithMany()
                .HasForeignKey(ci => ci.ProductoId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CarritoDCompras>()
                .HasOne(c => c.Usuario)
                .WithMany()
                .HasForeignKey(c => c.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Rol)
                .WithMany()
                .HasForeignKey(u => u.RolId)
                .OnDelete(DeleteBehavior.Cascade);

            // 👇 ÍNDICES ÚNICOS (Reglas de negocio a nivel de BD).
            // Evita que un producto se duplique en la misma canasta.
            modelBuilder.Entity<CarritoItem>()
                .HasIndex(ci => new { ci.CarritoId, ci.ProductoId })
                .IsUnique();

            // Evita correos duplicados.
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Evita roles duplicados.
            modelBuilder.Entity<Rol>()
                .HasIndex(r => r.Nombre)
                .IsUnique();
        }
    }
}