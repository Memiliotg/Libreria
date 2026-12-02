using Libreria.Web.Models;
using Libreria.Web.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace Libreria.Web.Controllers;

public class PrestamosController(ServicioApi api) : ControladorCrud<Prestamo>(api)
{
    protected override string Ruta => "api/prestamos";

    protected override bool Coincide(Prestamo p, string texto) =>
        Contiene(p.TituloLibro, texto) || Contiene(p.NombreCliente, texto) || Contiene(p.Estado, texto);

    protected override Prestamo Nuevo()
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        return new Prestamo { FechaPrestamo = hoy, FechaVencimiento = hoy.AddDays(14) };
    }

    protected override Task CargarOpcionesAsync() => CargarLibrosYClientesAsync();

    [HttpPost]
    public async Task<IActionResult> Devolver(int id)
    {
        var resultado = await Api.EjecutarAsync($"{Ruta}/{id}/devolver");
        Notificar(resultado, "Préstamo devuelto.");
        return RedirectToAction(nameof(Index));
    }
}
