using Libreria.Api.Data;
using Libreria.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Libreria.Api.Controllers;

[Route("api/libros")]
public class LibrosController(LibreriaDb db) : ControladorBase
{
    [HttpGet]
    public async Task<IActionResult> Listar() =>
        Ok(await db.Libros.OrderBy(l => l.Titulo)
            .Select(l => new
            {
                l.Id, l.Titulo, l.Autor, l.Isbn, l.Anio, l.Cantidad,
                Disponibles = l.Cantidad - db.Prestamos.Count(p => p.LibroId == l.Id && p.FechaDevolucion == null)
            })
            .ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id) =>
        await db.Libros.FindAsync(id) is { } libro ? Ok(libro) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Crear(Libro libro)
    {
        libro.Id = 0;
        db.Libros.Add(libro);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Obtener), new { id = libro.Id }, libro);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, Libro datos)
    {
        var libro = await db.Libros.FindAsync(id);
        if (libro is null) return NotFound();

        var prestados = await db.Prestamos.CountAsync(p => p.LibroId == id && p.FechaDevolucion == null);
        if (datos.Cantidad < prestados)
            return Conflicto($"Hay {prestados} ejemplar(es) prestado(s); la cantidad no puede ser menor.");

        libro.Titulo = datos.Titulo;
        libro.Autor = datos.Autor;
        libro.Isbn = datos.Isbn;
        libro.Anio = datos.Anio;
        libro.Cantidad = datos.Cantidad;
        await db.SaveChangesAsync();
        return Ok(libro);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var libro = await db.Libros.FindAsync(id);
        if (libro is null) return NotFound();
        if (await db.Prestamos.AnyAsync(p => p.LibroId == id))
            return Conflicto("El libro tiene préstamos registrados; elimínelos primero.");
        if (await db.Compras.AnyAsync(c => c.LibroId == id))
            return Conflicto("El libro tiene compras registradas; elimínelas primero.");
        db.Libros.Remove(libro);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
