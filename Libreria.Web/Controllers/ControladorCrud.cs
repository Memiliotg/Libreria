using Libreria.Web.Models;
using Libreria.Web.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Libreria.Web.Controllers;

public abstract class ControladorCrud<T>(ServicioApi api) : Controller where T : class, IEntidad, new()
{
    protected ServicioApi Api { get; } = api;

    protected abstract string Ruta { get; }

    protected abstract bool Coincide(T registro, string texto);

    protected virtual T Nuevo() => new();

    protected virtual Task CargarOpcionesAsync() => Task.CompletedTask;

    [HttpGet]
    public async Task<IActionResult> Index(string? buscar)
    {
        var lista = await Api.ListarAsync<T>(Ruta);
        if (!string.IsNullOrWhiteSpace(buscar))
            lista = lista.Where(r => Coincide(r, buscar.Trim())).ToList();
        ViewBag.Buscar = buscar;
        return View(lista);
    }

    [HttpGet]
    public async Task<IActionResult> Crear()
    {
        await CargarOpcionesAsync();
        return PartialView("_Formulario", Nuevo());
    }

    [HttpPost]
    public Task<IActionResult> Crear(T modelo) =>
        GuardarAsync(modelo, () => Api.CrearAsync(Ruta, modelo));

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var modelo = await Api.ObtenerAsync<T>($"{Ruta}/{id}");
        if (modelo is null)
        {
            TempData["Error"] = "El registro no existe.";
            return Json(new { exito = false });
        }
        await CargarOpcionesAsync();
        return PartialView("_Formulario", modelo);
    }

    [HttpPost]
    public Task<IActionResult> Editar(int id, T modelo) =>
        GuardarAsync(modelo, () => Api.ActualizarAsync($"{Ruta}/{id}", modelo));

    [HttpPost]
    public async Task<IActionResult> Eliminar(int id)
    {
        var resultado = await Api.EliminarAsync($"{Ruta}/{id}");
        Notificar(resultado, "Registro eliminado.");
        return RedirectToAction(nameof(Index));
    }

    protected static bool Contiene(string? valor, string texto) =>
        valor?.Contains(texto, StringComparison.OrdinalIgnoreCase) == true;

    protected void Notificar(ResultadoApi resultado, string mensajeExito)
    {
        if (resultado.Exito) TempData["Mensaje"] = mensajeExito;
        else TempData["Error"] = resultado.Error ?? string.Join(" ", resultado.Errores.Values.SelectMany(e => e));
    }

    protected async Task CargarLibrosYClientesAsync()
    {
        var libros = await Api.ListarAsync<Libro>("api/libros");
        var clientes = await Api.ListarAsync<Cliente>("api/clientes");
        ViewBag.Libros = libros
            .Select(l => new SelectListItem($"{l.Titulo} ({l.Disponibles} disp.)", l.Id.ToString()))
            .ToList();
        ViewBag.Clientes = clientes
            .Select(c => new SelectListItem(c.Nombre, c.Id.ToString()))
            .ToList();
    }

    private async Task<IActionResult> GuardarAsync(T modelo, Func<Task<ResultadoApi>> operacion)
    {
        if (ModelState.IsValid)
        {
            var resultado = await operacion();
            if (resultado.Exito)
            {
                TempData["Mensaje"] = "Cambios guardados.";
                return Json(new { exito = true });
            }
            AgregarErrores(resultado);
        }
        await CargarOpcionesAsync();
        return PartialView("_Formulario", modelo);
    }

    private void AgregarErrores(ResultadoApi resultado)
    {
        var propiedades = typeof(T).GetProperties().Select(p => p.Name).ToList();
        foreach (var (clave, mensajes) in resultado.Errores)
        {
            var nombre = clave.TrimStart('$', '.');
            var propiedad = propiedades.FirstOrDefault(p => p.Equals(nombre, StringComparison.OrdinalIgnoreCase)) ?? "";
            foreach (var mensaje in mensajes) ModelState.AddModelError(propiedad, mensaje);
        }
        if (resultado.Error is not null) ModelState.AddModelError("", resultado.Error);
    }
}
