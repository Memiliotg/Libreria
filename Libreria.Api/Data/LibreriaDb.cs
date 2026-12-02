using Libreria.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Libreria.Api.Data;

public class LibreriaDb(DbContextOptions<LibreriaDb> options) : DbContext(options)
{
    public DbSet<Libro> Libros => Set<Libro>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Prestamo> Prestamos => Set<Prestamo>();
    public DbSet<Compra> Compras => Set<Compra>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Compra>(e =>
        {
            e.Ignore(c => c.Total);
            e.Property(c => c.PrecioUnitario).HasPrecision(12, 2);
            e.HasOne(c => c.Libro).WithMany().HasForeignKey(c => c.LibroId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(c => c.Cliente).WithMany().HasForeignKey(c => c.ClienteId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Prestamo>()
            .HasOne(p => p.Libro).WithMany()
            .HasForeignKey(p => p.LibroId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<Prestamo>()
            .HasOne(p => p.Cliente).WithMany()
            .HasForeignKey(p => p.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<Libro>().HasData(
            new Libro { Id = 1, Titulo = "Cien años de soledad", Autor = "Gabriel García Márquez", Isbn = "9780307474728", Anio = 1967, Cantidad = 3 },
            new Libro { Id = 2, Titulo = "Don Quijote de la Mancha", Autor = "Miguel de Cervantes", Isbn = "9788491050297", Anio = 1605, Cantidad = 2 },
            new Libro { Id = 3, Titulo = "Ficciones", Autor = "Jorge Luis Borges", Isbn = "9780802130303", Anio = 1944, Cantidad = 1 });

        b.Entity<Cliente>().HasData(
            new Cliente { Id = 1, Nombre = "Ana Pérez", Documento = "12345678", Email = "ana@example.com", Telefono = "555-0101" },
            new Cliente { Id = 2, Nombre = "Luis Gómez", Documento = "87654321", Email = "luis@example.com", Telefono = "555-0102" });
    }

    public void CrearOActualizar()
    {
        if (Database.EnsureCreated()) return;

        var script = Database.GenerateCreateScript();
        foreach (var sentencia in script.Split(';'))
        {
            var sql = sentencia.Trim();
            if (sql.StartsWith("CREATE TABLE ", StringComparison.OrdinalIgnoreCase))
                sql = "CREATE TABLE IF NOT EXISTS " + sql["CREATE TABLE ".Length..];
            else if (sql.StartsWith("CREATE INDEX ", StringComparison.OrdinalIgnoreCase))
                sql = "CREATE INDEX IF NOT EXISTS " + sql["CREATE INDEX ".Length..];
            else
                continue;
            Database.ExecuteSqlRaw(sql);
        }
    }
}
