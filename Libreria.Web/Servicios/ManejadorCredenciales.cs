using System.Net.Http.Headers;

namespace Libreria.Web.Servicios;

public class ManejadorCredenciales(IHttpContextAccessor accesorContexto) : DelegatingHandler
{
    public const string TipoClaim = "credenciales_api";

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage solicitud, CancellationToken cancelacion)
    {
        if (solicitud.Headers.Authorization is null &&
            accesorContexto.HttpContext?.User.FindFirst(TipoClaim)?.Value is { } credenciales)
        {
            solicitud.Headers.Authorization = new AuthenticationHeaderValue("Basic", credenciales);
        }
        return base.SendAsync(solicitud, cancelacion);
    }
}
