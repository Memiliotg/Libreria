using Libreria.Web.Models;
using Libreria.Web.Servicios;

namespace Libreria.Web.Controllers;

public class ClientesController(ServicioApi api) : ControladorCrud<Cliente>(api)
{
    protected override string Ruta => "api/clientes";

    protected override bool Coincide(Cliente c, string texto) =>
        Contiene(c.Nombre, texto) || Contiene(c.Documento, texto) ||
        Contiene(c.Email, texto) || Contiene(c.Telefono, texto);
}
