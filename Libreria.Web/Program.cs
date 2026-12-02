using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.Extensions.WebEncoders;
using Libreria.Web.Servicios;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(o =>
{
    o.Filters.Add(new AuthorizeFilter());
    o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    o.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(_ => "Este campo es obligatorio.");
    o.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor((valor, _) => $"El valor '{valor}' no es válido.");
    o.ModelBindingMessageProvider.SetValueIsInvalidAccessor(valor => $"El valor '{valor}' no es válido.");
});

builder.Services.Configure<WebEncoderOptions>(o =>
    o.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Cuenta/Login";
        o.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<ManejadorCredenciales>();
builder.Services
    .AddHttpClient<ServicioApi>(c => c.BaseAddress = new Uri(builder.Configuration["UrlApi"] ?? "http://localhost:5081/"))
    .AddHttpMessageHandler<ManejadorCredenciales>();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.Use(async (contexto, siguiente) =>
{
    try
    {
        await siguiente();
    }
    catch (NoAutorizadoException)
    {
        await contexto.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        contexto.Response.Redirect("/Cuenta/Login");
    }
    catch (HttpRequestException)
    {
        contexto.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        contexto.Response.ContentType = "text/plain; charset=utf-8";
        await contexto.Response.WriteAsync(
            $"No se pudo conectar con la API en {app.Configuration["UrlApi"]}. Verifique que Libreria.Api esté en ejecución.");
    }
});

app.MapControllerRoute("default", "{controller=Libros}/{action=Index}/{id?}");

app.Run();
