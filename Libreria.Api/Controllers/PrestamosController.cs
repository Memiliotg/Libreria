using Libreria.Api.Data;
using Libreria.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Libreria.Api.Controllers;

[Route("api/prestamos")]
public class PrestamosController(LibreriaDb db) : ControladorBase
{
    [HttpGet]
    public async Task<IActionResult> Listar() =>
        Ok(await db.Prestamos
            .OrderByDescending(p => p.FechaPrestamo).ThenByDescending(p => p.Id)
            .Select(p => new
            {
                p.Id, p.LibroId, p.ClienteId, p.FechaPrestamo, p.FechaVencimiento, p.FechaDevolucion,
                Libro = p.Libro!.Titulo,
                Cliente = p.Cliente!.Nombre
            })
            .ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id) =>
        await db.Prestamos.FindAsync(id) is { } prestamo ? Ok(prestamo) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Crear(PrestamoInput datos)
    {
        if (await ValidarAsync(datos, null) is { } error) return error;
        var prestamo = new Prestamo();
        Copiar(datos, prestamo);
        db.Prestamos.Add(prestamo);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Obtener), new { id = prestamo.Id }, prestamo);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, PrestamoInput datos)
    {
        var prestamo = await db.Prestamos.FindAsync(id);
        if (prestamo is null) return NotFound();
        if (await ValidarAsync(datos, id) is { } error) return error;
        Copiar(datos, prestamo);
        await db.SaveChangesAsync();
        return Ok(prestamo);
    }

    [HttpPost("{id:int}/devolver")]
    public async Task<IActionResult> Devolver(int id)
    {
        var prestamo = await db.Prestamos.FindAsync(id);
        if (prestamo is null) return NotFound();
        if (prestamo.FechaDevolucion is not null) return Conflicto("El préstamo ya fue devuelto.");
        prestamo.FechaDevolucion = DateOnly.FromDateTime(DateTime.Today);
        await db.SaveChangesAsync();
        return Ok(prestamo);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var prestamo = await db.Prestamos.FindAsync(id);
        if (prestamo is null) return NotFound();
        db.Prestamos.Remove(prestamo);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<IActionResult?> ValidarAsync(PrestamoInput datos, int? idActual)
    {
        var libro = await db.Libros.FindAsync(datos.LibroId);
        if (libro is null) return Conflicto("El libro no existe.");
        if (!await db.Clientes.AnyAsync(c => c.Id == datos.ClienteId)) return Conflicto("El cliente no existe.");
        if (datos.FechaVencimiento < datos.FechaPrestamo)
            return Conflicto("La fecha de vencimiento no puede ser anterior a la del préstamo.");
        if (datos.FechaDevolucion is { } devolucion && devolucion < datos.FechaPrestamo)
            return Conflicto("La fecha de devolución no puede ser anterior a la del préstamo.");

        if (datos.FechaDevolucion is null)
        {
            var activos = await db.Prestamos.CountAsync(p =>
                p.LibroId == datos.LibroId && p.FechaDevolucion == null && p.Id != idActual);
            if (activos >= libro.Cantidad)
                return Conflicto($"No hay ejemplares disponibles de \"{libro.Titulo}\".");
        }
        return null;
    }

    private static void Copiar(PrestamoInput datos, Prestamo prestamo)
    {
        prestamo.LibroId = datos.LibroId;
        prestamo.ClienteId = datos.ClienteId;
        prestamo.FechaPrestamo = datos.FechaPrestamo;
        prestamo.FechaVencimiento = datos.FechaVencimiento;
        prestamo.FechaDevolucion = datos.FechaDevolucion;
    }
}
