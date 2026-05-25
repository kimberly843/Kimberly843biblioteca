using Microsoft.EntityFrameworkCore;

using sistema_de_informacion_bibliotecaria_sib;
using sistema_de_informacion_bibliotecaria_sib.Models;

public class BibliotecaContext : DbContext
{
    public BibliotecaContext(DbContextOptions<BibliotecaContext> options)
        : base(options)
    {
    }

    // Tablas
    public DbSet<Prestamo> Prestamos { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Libro> Libros { get; set; }
    public DbSet<Categoria> Categorias { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);


        modelBuilder.Entity<Prestamo>()
                 .HasOne(p => p.Usuario)
                 .WithMany(u => u.Prestamos)
                 .HasForeignKey(p => p.IdUsuario)
                 .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Prestamo>()
            .HasOne(p => p.Libro)
            .WithMany(l => l.Prestamos)
            .HasForeignKey(p => p.IdLibro)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { IdCategoria = 1, NombreCategoria = "Ficción" },
            new Categoria { IdCategoria = 2, NombreCategoria = "Recetas de Cocina" },
            new Categoria { IdCategoria = 3, NombreCategoria = "Historias de terror" },
            new Categoria { IdCategoria = 4, NombreCategoria = "Historias de Romance" },
            new Categoria { IdCategoria = 5, NombreCategoria = "El Principito" }
        );
    }
}
