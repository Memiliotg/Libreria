using Libreria.Api.Data;
using Libreria.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Libreria.Api.Controllers;

[Route("api/clientes")]
public class ClientesController(LibreriaDb db) : ControladorBase
{
    [HttpGet]
    public async Task<IActionResult> Listar() =>
        Ok(await db.Clientes.OrderBy(c => c.Nombre).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id) =>
        await db.Clientes.FindAsync(id) is { } cliente ? Ok(cliente) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Crear(Cliente cliente)
    {
        cliente.Id = 0;
        db.Clientes.Add(cliente);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Obtener), new { id = cliente.Id }, cliente);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, Cliente datos)
    {
        var cliente = await db.Clientes.FindAsync(id);
        if (cliente is null) return NotFound();
        cliente.Nombre = datos.Nombre;
        cliente.Documento = datos.Documento;
        cliente.Email = datos.Email;
        cliente.Telefono = datos.Telefono;
        await db.SaveChangesAsync();
        return Ok(cliente);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var cliente = await db.Clientes.FindAsync(id);
        if (cliente is null) return NotFound();
        if (await db.Prestamos.AnyAsync(p => p.ClienteId == id))
            return Conflicto("El cliente tiene préstamos registrados; elimínelos primero.");
        if (await db.Compras.AnyAsync(c => c.ClienteId == id))
            return Conflicto("El cliente tiene compras registradas; elimínelas primero.");
        db.Clientes.Remove(cliente);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
