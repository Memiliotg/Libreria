using System.Security.Claims;
using System.Text;
using Libreria.Web.Models;
using Libreria.Web.Servicios;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Libreria.Web.Controllers;

[AllowAnonymous]
public class CuentaController(ServicioApi api) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl) => View(new Login { UrlRetorno = returnUrl });

    [HttpPost]
    public async Task<IActionResult> Login(Login modelo)
    {
        if (!ModelState.IsValid) return View(modelo);

        var credenciales = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{modelo.Usuario}:{modelo.Clave}"));
        if (!await api.ValidarCredencialesAsync(credenciales))
        {
            ModelState.AddModelError("", "Usuario o clave incorrectos.");
            return View(modelo);
        }

        var identidad = new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, modelo.Usuario!), new Claim(ManejadorCredenciales.TipoClaim, credenciales)],
            CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identidad));

        return LocalRedirect(Url.IsLocalUrl(modelo.UrlRetorno) ? modelo.UrlRetorno! : "/");
    }

    [HttpPost]
    public async Task<IActionResult> Salir()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }
}
