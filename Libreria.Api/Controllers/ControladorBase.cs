using Microsoft.AspNetCore.Mvc;

namespace Libreria.Api.Controllers;

[ApiController]
public abstract class ControladorBase : ControllerBase
{
    protected ObjectResult Conflicto(string mensaje) =>
        Problem(detail: mensaje, statusCode: StatusCodes.Status409Conflict);
}
