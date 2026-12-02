using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Libreria.Api.Auth;

public class BasicAuthOptions : AuthenticationSchemeOptions
{
    public string Usuario { get; set; } = "admin";
    public string Clave { get; set; } = "admin";
}

public class BasicAuthHandler(
    IOptionsMonitor<BasicAuthOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder) : AuthenticationHandler<BasicAuthOptions>(options, logger, encoder)
{
    public const string SchemeName = "Basic";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("Authorization", out var header))
            return Task.FromResult(AuthenticateResult.NoResult());

        if (!AuthenticationHeaderValue.TryParse(header, out var auth) ||
            !SchemeName.Equals(auth.Scheme, StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrEmpty(auth.Parameter))
            return Task.FromResult(AuthenticateResult.Fail("Encabezado Authorization inválido"));

        string credenciales;
        try
        {
            credenciales = Encoding.UTF8.GetString(Convert.FromBase64String(auth.Parameter));
        }
        catch (FormatException)
        {
            return Task.FromResult(AuthenticateResult.Fail("Base64 inválido"));
        }

        var sep = credenciales.IndexOf(':');
        if (sep < 0)
            return Task.FromResult(AuthenticateResult.Fail("Formato inválido"));

        var usuario = credenciales[..sep];
        var clave = credenciales[(sep + 1)..];

        if (!IgualSeguro(usuario, Options.Usuario) || !IgualSeguro(clave, Options.Clave))
            return Task.FromResult(AuthenticateResult.Fail("Usuario o clave incorrectos"));

        var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, usuario)], SchemeName);
        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.StatusCode = StatusCodes.Status401Unauthorized;
        Response.Headers.WWWAuthenticate = "Basic realm=\"Libreria\", charset=\"UTF-8\"";
        return Task.CompletedTask;
    }

    private static bool IgualSeguro(string a, string b) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(a), Encoding.UTF8.GetBytes(b));
}
