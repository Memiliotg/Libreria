using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Libreria.Web.Servicios;

public class NoAutorizadoException : Exception;

public class ResultadoApi
{
    public bool Exito { get; init; }
    public string? Error { get; init; }
    public Dictionary<string, string[]> Errores { get; init; } = [];
}

public class ServicioApi(HttpClient http)
{
    private static readonly JsonSerializerOptions Opciones = new(JsonSerializerDefaults.Web);

    public async Task<bool> ValidarCredencialesAsync(string credenciales)
    {
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, "api/login");
        solicitud.Headers.Authorization = new AuthenticationHeaderValue("Basic", credenciales);
        using var respuesta = await http.SendAsync(solicitud);
        return respuesta.IsSuccessStatusCode;
    }

    public async Task<List<T>> ListarAsync<T>(string ruta) => await ObtenerAsync<List<T>>(ruta) ?? [];

    public async Task<T?> ObtenerAsync<T>(string ruta)
    {
        using var respuesta = await http.GetAsync(ruta);
        VerificarAutorizacion(respuesta);
        if (respuesta.StatusCode == HttpStatusCode.NotFound) return default;
        respuesta.EnsureSuccessStatusCode();
        return await respuesta.Content.ReadFromJsonAsync<T>(Opciones);
    }

    public Task<ResultadoApi> CrearAsync<T>(string ruta, T datos) => EnviarAsync(HttpMethod.Post, ruta, datos);

    public Task<ResultadoApi> ActualizarAsync<T>(string ruta, T datos) => EnviarAsync(HttpMethod.Put, ruta, datos);

    public Task<ResultadoApi> EliminarAsync(string ruta) => EnviarAsync<object>(HttpMethod.Delete, ruta, null);

    public Task<ResultadoApi> EjecutarAsync(string ruta) => EnviarAsync<object>(HttpMethod.Post, ruta, null);

    private async Task<ResultadoApi> EnviarAsync<T>(HttpMethod metodo, string ruta, T? datos)
    {
        using var solicitud = new HttpRequestMessage(metodo, ruta);
        if (datos is not null) solicitud.Content = JsonContent.Create(datos, options: Opciones);
        using var respuesta = await http.SendAsync(solicitud);
        VerificarAutorizacion(respuesta);
        if (respuesta.IsSuccessStatusCode) return new ResultadoApi { Exito = true };
        return await LeerErrorAsync(respuesta);
    }

    private static void VerificarAutorizacion(HttpResponseMessage respuesta)
    {
        if (respuesta.StatusCode == HttpStatusCode.Unauthorized) throw new NoAutorizadoException();
    }

    private static async Task<ResultadoApi> LeerErrorAsync(HttpResponseMessage respuesta)
    {
        var porDefecto = respuesta.StatusCode == HttpStatusCode.NotFound
            ? "El registro no existe."
            : $"Error {(int)respuesta.StatusCode} de la API.";
        try
        {
            var problema = await respuesta.Content.ReadFromJsonAsync<ProblemaApi>(Opciones);
            return new ResultadoApi
            {
                Error = problema?.Detail ?? (problema?.Errors is { Count: > 0 } ? null : porDefecto),
                Errores = problema?.Errors ?? []
            };
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
            return new ResultadoApi { Error = porDefecto };
        }
    }

    private record ProblemaApi(string? Title, string? Detail, Dictionary<string, string[]>? Errors);
}
