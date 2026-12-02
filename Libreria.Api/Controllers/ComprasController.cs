using Libreria.Api.Data;
using Libreria.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Libreria.Api.Controllers;

[Route("api/compras")]
public class ComprasController(LibreriaDb db) : ControladorBase
{
    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var lista = await db.Compras
            .OrderByDescending(c => c.Fecha).ThenByDescending(c => c.Id)
            .Select(c => new
            {
                c.Id, c.ClienteId, c.LibroId, c.Fecha, c.Cantidad, c.PrecioUnitario,
                Cliente = c.Cliente!.Nombre,
                Libro = c.Libro!.Titulo
            })
            .ToListAsync();

        return Ok(lista.Select(c => new
        {
            c.Id, c.ClienteId, c.LibroId, c.Fecha, c.Cantidad, c.PrecioUnitario,
            Total = c.Cantidad * c.PrecioUnitario, c.Cliente, c.Libro
        }));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id) =>
        await db.Compras.FindAsync(id) is { } compra ? Ok(compra) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Crear(CompraInput datos)
    {
        if (await ValidarAsync(datos) is { } error) return error;
        var compra = new Compra();
        await AplicarAsync(datos, compra);
        db.Compras.Add(compra);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Obtener), new { id = compra.Id }, compra);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, CompraInput datos)
    {
        var compra = await db.Compras.FindAsync(id);
        if (compra is null) return NotFound();

        var libroAnterior = await db.Libros.FindAsync(compra.LibroId);
        if (libroAnterior is not null) libroAnterior.Cantidad += compra.Cantidad;

        if (await ValidarAsync(datos) is { } error) return error;
        await AplicarAsync(datos, compra);
        await db.SaveChangesAsync();
        return Ok(compra);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var compra = await db.Compras.FindAsync(id);
        if (compra is null) return NotFound();
        var libro = await db.Libros.FindAsync(compra.LibroId);
        if (libro is not null) libro.Cantidad += compra.Cantidad;
        db.Compras.Remove(compra);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<IActionResult?> ValidarAsync(CompraInput datos)
    {
        if (!await db.Clientes.AnyAsync(c => c.Id == datos.ClienteId)) return Conflicto("El cliente no existe.");
        var libro = await db.Libros.FindAsync(datos.LibroId);
        if (libro is null) return Conflicto("El libro no existe.");

        var prestados = await db.Prestamos.CountAsync(p => p.LibroId == libro.Id && p.FechaDevolucion == null);
        var disponibles = libro.Cantidad - prestados;
        if (datos.Cantidad > disponibles)
            return Conflicto($"Solo hay {Math.Max(disponibles, 0)} ejemplar(es) disponible(s) de \"{libro.Titulo}\".");
        return null;
    }

    private async Task AplicarAsync(CompraInput datos, Compra compra)
    {
        var libro = (await db.Libros.FindAsync(datos.LibroId))!;
        libro.Cantidad -= datos.Cantidad;
        compra.ClienteId = datos.ClienteId;
        compra.LibroId = datos.LibroId;
        compra.Fecha = datos.Fecha;
        compra.Cantidad = datos.Cantidad;
        compra.PrecioUnitario = datos.PrecioUnitario;
    }
}
