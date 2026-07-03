using ExamenPractico.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamenPractico
{
    public class ClaseContext : DbContext
    {
        public ClaseContext(DbContextOptions<ClaseContext> options)
            : base(options)
        {
        }

        // DbSet
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Producto> Productos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            // CATEGORIAS
          
            List<Categoria> categoriasInit = new()
            {
                new Categoria { CategoriaId = Guid.Parse("11111111-1111-1111-1111-111111111111"), Nombre = "Tenis Casuales" },
                new Categoria { CategoriaId = Guid.Parse("22222222-2222-2222-2222-222222222222"), Nombre = "Sandalias" },
                new Categoria { CategoriaId = Guid.Parse("33333333-3333-3333-3333-333333333333"), Nombre = "Botas" },
                new Categoria { CategoriaId = Guid.Parse("44444444-4444-4444-4444-444444444444"), Nombre = "Zapatos Altos" },
                new Categoria { CategoriaId = Guid.Parse("55555555-5555-5555-5555-555555555555"), Nombre = "Tenis Deportivos" },
                new Categoria { CategoriaId = Guid.Parse("66666666-6666-6666-6666-666666666666"), Nombre = "Zapatos Bajos" },
                new Categoria { CategoriaId = Guid.Parse("77777777-7777-7777-7777-777777777777"), Nombre = "Mocasines" }
            };

            modelBuilder.Entity<Categoria>(categoria =>
            {
                categoria.ToTable("Categoria");

                categoria.HasKey(c => c.CategoriaId);

                categoria.Property(c => c.Nombre)
                    .IsRequired()
                    .HasMaxLength(100);

                categoria.HasData(categoriasInit);
            });

            // PRODUCTOS
    
            List<Producto> productosInit = new()
            {
                // TENIS CASUALES
                new Producto
                {
                    ProductoId = Guid.Parse("a1111111-1111-1111-1111-111111111111"),
                    Nombre = "Nike Air Casual",
                    Descripcion = "Tenis cómodos para uso diario.",
                    Precio = 1499.99,
                    Imagen = "imagenes/nike_air_casual.jpg",
                    CategoriaId = Guid.Parse("11111111-1111-1111-1111-111111111111")
                },
                new Producto
                {
                    ProductoId = Guid.Parse("a1111111-1111-1111-1111-111111111112"),
                    Nombre = "Adidas Urban",
                    Descripcion = "Diseño moderno y ligero.",
                    Precio = 1399.99,
                    Imagen = "imagenes/adidas_urban.jpg",
                    CategoriaId = Guid.Parse("11111111-1111-1111-1111-111111111111")
                },
                new Producto
                {
                    ProductoId = Guid.Parse("a1111111-1111-1111-1111-111111111113"),
                    Nombre = "Puma Street",
                    Descripcion = "Ideal para caminar.",
                    Precio = 1299.99,
                    Imagen = "imagenes/puma_street.jpg",
                    CategoriaId = Guid.Parse("11111111-1111-1111-1111-111111111111")
                },

                // SANDALIAS
                new Producto
                {
                    ProductoId = Guid.Parse("a2222222-2222-2222-2222-222222222221"),
                    Nombre = "Sandalia Playa",
                    Descripcion = "Cómoda y fresca.",
                    Precio = 599.99,
                    Imagen = "imagenes/sandalia1.jpg",
                    CategoriaId = Guid.Parse("22222222-2222-2222-2222-222222222222")
                },
                new Producto
                {
                    ProductoId = Guid.Parse("a2222222-2222-2222-2222-222222222222"),
                    Nombre = "Sandalia Dama",
                    Descripcion = "Elegante.",
                    Precio = 699.99,
                    Imagen = "imagenes/sandalia2.jpg",
                    CategoriaId = Guid.Parse("22222222-2222-2222-2222-222222222222")
                },

                // BOTAS
                new Producto
                {
                    ProductoId = Guid.Parse("a3333333-3333-3333-3333-333333333331"),
                    Nombre = "Bota Vaquera",
                    Descripcion = "Cuero genuino.",
                    Precio = 2499.99,
                    Imagen = "imagenes/bota1.jpg",
                    CategoriaId = Guid.Parse("33333333-3333-3333-3333-333333333333")
                },
                new Producto
                {
                    ProductoId = Guid.Parse("a3333333-3333-3333-3333-333333333332"),
                    Nombre = "Bota Industrial",
                    Descripcion = "Punta de acero.",
                    Precio = 1899.99,
                    Imagen = "imagenes/bota2.jpg",
                    CategoriaId = Guid.Parse("33333333-3333-3333-3333-333333333333")
                },

                // ZAPATOS ALTOS
                new Producto
                {
                    ProductoId = Guid.Parse("a4444444-4444-4444-4444-444444444441"),
                    Nombre = "Tacón Elegance",
                    Descripcion = "Tacón alto.",
                    Precio = 1299.99,
                    Imagen = "imagenes/alto1.jpg",
                    CategoriaId = Guid.Parse("44444444-4444-4444-4444-444444444444")
                },
                new Producto
                {
                    ProductoId = Guid.Parse("a4444444-4444-4444-4444-444444444442"),
                    Nombre = "Tacón Fiesta",
                    Descripcion = "Ideal para eventos.",
                    Precio = 1399.99,
                    Imagen = "imagenes/alto2.jpg",
                    CategoriaId = Guid.Parse("44444444-4444-4444-4444-444444444444")
                },

                // TENIS DEPORTIVOS
                new Producto
                {
                    ProductoId = Guid.Parse("a5555555-5555-5555-5555-555555555551"),
                    Nombre = "Nike Running",
                    Descripcion = "Para correr.",
                    Precio = 2299.99,
                    Imagen = "imagenes/deportivo1.jpg",
                    CategoriaId = Guid.Parse("55555555-5555-5555-5555-555555555555")
                },
                new Producto
                {
                    ProductoId = Guid.Parse("a5555555-5555-5555-5555-555555555552"),
                    Nombre = "Adidas Boost",
                    Descripcion = "Gran amortiguación.",
                    Precio = 2399.99,
                    Imagen = "imagenes/deportivo2.jpg",
                    CategoriaId = Guid.Parse("55555555-5555-5555-5555-555555555555")
                },

                // ZAPATOS BAJOS
                new Producto
                {
                    ProductoId = Guid.Parse("a6666666-6666-6666-6666-666666666661"),
                    Nombre = "Zapato Casual Negro",
                    Descripcion = "Elegante.",
                    Precio = 999.99,
                    Imagen = "imagenes/bajo1.jpg",
                    CategoriaId = Guid.Parse("66666666-6666-6666-6666-666666666666")
                },
                new Producto
                {
                    ProductoId = Guid.Parse("a6666666-6666-6666-6666-666666666662"),
                    Nombre = "Zapato Café",
                    Descripcion = "Cuero.",
                    Precio = 1099.99,
                    Imagen = "imagenes/bajo2.jpg",
                    CategoriaId = Guid.Parse("66666666-6666-6666-6666-666666666666")
                },

                // MOCASINES
                new Producto
                {
                    ProductoId = Guid.Parse("a7777777-7777-7777-7777-777777777771"),
                    Nombre = "Mocasín Negro",
                    Descripcion = "Muy cómodo.",
                    Precio = 1199.99,
                    Imagen = "imagenes/mocasin1.jpg",
                    CategoriaId = Guid.Parse("77777777-7777-7777-7777-777777777777")
                },
                new Producto
                {
                    ProductoId = Guid.Parse("a7777777-7777-7777-7777-777777777772"),
                    Nombre = "Mocasín Café",
                    Descripcion = "Cuero.",
                    Precio = 1299.99,
                    Imagen = "imagenes/mocasin2.jpg",
                    CategoriaId = Guid.Parse("77777777-7777-7777-7777-777777777777")
                }
            };

            modelBuilder.Entity<Producto>(producto =>
            {
                producto.ToTable("Producto");

                producto.HasKey(p => p.ProductoId);

                producto.Property(p => p.Nombre)
                    .IsRequired()
                    .HasMaxLength(200);

                producto.Property(p => p.Descripcion)
                    .HasMaxLength(500);

                producto.Property(p => p.Precio)
                    .IsRequired();

                producto.Property(p => p.Imagen)
                    .HasMaxLength(250);

                producto.HasOne(p => p.Categoria)
                    .WithMany()
                    .HasForeignKey(p => p.CategoriaId);

                producto.HasData(productosInit);
            });
        }
    }
}