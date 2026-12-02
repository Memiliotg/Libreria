using Libreria.Web.Models;
using Libreria.Web.Servicios;

namespace Libreria.Web.Controllers;

public class LibrosController(ServicioApi api) : ControladorCrud<Libro>(api)
{
    protected override string Ruta => "api/libros";

    protected override bool Coincide(Libro l, string texto) =>
        Contiene(l.Titulo, texto) || Contiene(l.Autor, texto) || Contiene(l.Isbn, texto);
}
