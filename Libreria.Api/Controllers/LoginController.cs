using Microsoft.AspNetCore.Mvc;

namespace Libreria.Api.Controllers;

[Route("api/login")]
public class LoginController : ControladorBase
{
    [HttpGet]
    public IActionResult Verificar() => Ok(new { usuario = User.Identity?.Name });
}
