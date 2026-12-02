using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Libreria.Api.Models;

public class Libro
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El título es obligatorio."), MaxLength(200)]
    public string Titulo { get; set; } = "";

    [Required(ErrorMessage = "El autor es obligatorio."), MaxLength(150)]
    public string Autor { get; set; } = "";

    [MaxLength(20)]
    public string? Isbn { get; set; }

    [Range(0, 3000, ErrorMessage = "Año inválido.")]
    public int? Anio { get; set; }

    [Range(0, 10000, ErrorMessage = "La cantidad debe estar entre 0 y 10000.")]
    public int Cantidad { get; set; } = 1;
}

public class Cliente
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio."), MaxLength(150)]
    public string Nombre { get; set; } = "";

    [MaxLength(30)]
    public string? Documento { get; set; }

    [EmailAddress(ErrorMessage = "El email no es válido."), MaxLength(150)]
    public string? Email { get; set; }

    [MaxLength(30)]
    public string? Telefono { get; set; }
}

public class Prestamo
{
    public int Id { get; set; }

    public int LibroId { get; set; }
    [JsonIgnore] public Libro? Libro { get; set; }

    public int ClienteId { get; set; }
    [JsonIgnore] public Cliente? Cliente { get; set; }

    public DateOnly FechaPrestamo { get; set; }
    public DateOnly FechaVencimiento { get; set; }
    public DateOnly? FechaDevolucion { get; set; }
}

public class Compra
{
    public int Id { get; set; }

    public int ClienteId { get; set; }
    [JsonIgnore] public Cliente? Cliente { get; set; }

    public int LibroId { get; set; }
    [JsonIgnore] public Libro? Libro { get; set; }

    public DateOnly Fecha { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }

    public decimal Total => Cantidad * PrecioUnitario;
}

public record CompraInput(
    int ClienteId,
    int LibroId,
    DateOnly Fecha,
    [Range(1, 1000, ErrorMessage = "La cantidad debe estar entre 1 y 1000.")] int Cantidad,
    [Range(typeof(decimal), "0", "1000000", ErrorMessage = "Precio inválido.")] decimal PrecioUnitario);

public record PrestamoInput(
    int LibroId,
    int ClienteId,
    DateOnly FechaPrestamo,
    DateOnly FechaVencimiento,
    DateOnly? FechaDevolucion);
