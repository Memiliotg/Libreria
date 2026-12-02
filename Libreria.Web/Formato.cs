using System.Globalization;

namespace Libreria.Web;

public static class Formato
{
    private static readonly CultureInfo Espanol = CultureInfo.GetCultureInfo("es");

    public static string Fecha(DateOnly? fecha) => fecha?.ToString("dd/MM/yyyy") ?? "";

    public static string Dinero(decimal? valor) => "$ " + (valor ?? 0).ToString("N2", Espanol);
}
