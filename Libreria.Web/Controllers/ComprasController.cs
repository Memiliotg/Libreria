using Libreria.Web.Models;
using Libreria.Web.Servicios;

namespace Libreria.Web.Controllers;

public class ComprasController(ServicioApi api) : ControladorCrud<Compra>(api)
{
    protected override string Ruta => "api/compras";

    protected override bool Coincide(Compra c, string texto) =>
        Contiene(c.TituloLibro, texto) || Contiene(c.NombreCliente, texto);

    protected override Compra Nuevo() => new() { Fecha = DateOnly.FromDateTime(DateTime.Today) };

    protected override Task CargarOpcionesAsync() => CargarLibrosYClientesAsync();
}
