using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Libreria.Web.Models;

public interface IEntidad
{
    int Id { get; }
}

public class Libro : IEntidad
{
    public int Id { get; set; }

    [Display(Name = "Título")]
    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(200, ErrorMessage = "Máximo 200 caracteres.")]
    public string? Titulo { get; set; }

    [Display(Name = "Autor")]
    [Required(ErrorMessage = "El autor es obligatorio.")]
    [StringLength(150, ErrorMessage = "Máximo 150 caracteres.")]
    public string? Autor { get; set; }

    [Display(Name = "ISBN")]
    [StringLength(20, ErrorMessage = "Máximo 20 caracteres.")]
    public string? Isbn { get; set; }

    [Display(Name = "Año")]
    [Range(0, 3000, ErrorMessage = "Año inválido.")]
    public int? Anio { get; set; }

    [Display(Name = "Cantidad de ejemplares")]
    [Required(ErrorMessage = "La cantidad es obligatoria.")]
    [Range(0, 10000, ErrorMessage = "La cantidad debe estar entre 0 y 10000.")]
    public int? Cantidad { get; set; } = 1;

    public int Disponibles { get; set; }
}

public class Cliente : IEntidad
{
    public int Id { get; set; }

    [Display(Name = "Nombre")]
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150, ErrorMessage = "Máximo 150 caracteres.")]
    public string? Nombre { get; set; }

    [Display(Name = "Documento")]
    [StringLength(30, ErrorMessage = "Máximo 30 caracteres.")]
    public string? Documento { get; set; }

    [Display(Name = "Email")]
    [EmailAddress(ErrorMessage = "El email no es válido.")]
    [StringLength(150, ErrorMessage = "Máximo 150 caracteres.")]
    public string? Email { get; set; }

    [Display(Name = "Teléfono")]
    [StringLength(30, ErrorMessage = "Máximo 30 caracteres.")]
    public string? Telefono { get; set; }
}

public class Prestamo : IEntidad
{
    public int Id { get; set; }

    [Display(Name = "Libro")]
    [Required(ErrorMessage = "Seleccione un libro.")]
    public int? LibroId { get; set; }

    [Display(Name = "Cliente")]
    [Required(ErrorMessage = "Seleccione un cliente.")]
    public int? ClienteId { get; set; }

    [Display(Name = "Fecha de préstamo")]
    [Required(ErrorMessage = "La fecha de préstamo es obligatoria.")]
    public DateOnly? FechaPrestamo { get; set; }

    [Display(Name = "Fecha de vencimiento")]
    [Required(ErrorMessage = "La fecha de vencimiento es obligatoria.")]
    public DateOnly? FechaVencimiento { get; set; }

    [Display(Name = "Fecha de devolución (vacío = no devuelto)")]
    public DateOnly? FechaDevolucion { get; set; }

    [JsonPropertyName("libro")]
    public string? TituloLibro { get; set; }

    [JsonPropertyName("cliente")]
    public string? NombreCliente { get; set; }

    [JsonIgnore]
    public string Estado =>
        FechaDevolucion is not null ? "Devuelto"
        : FechaVencimiento < DateOnly.FromDateTime(DateTime.Today) ? "Vencido"
        : "Activo";
}

public class Compra : IEntidad
{
    public int Id { get; set; }

    [Display(Name = "Cliente")]
    [Required(ErrorMessage = "Seleccione un cliente.")]
    public int? ClienteId { get; set; }

    [Display(Name = "Libro")]
    [Required(ErrorMessage = "Seleccione un libro.")]
    public int? LibroId { get; set; }

    [Display(Name = "Fecha")]
    [Required(ErrorMessage = "La fecha es obligatoria.")]
    public DateOnly? Fecha { get; set; }

    [Display(Name = "Cantidad")]
    [Required(ErrorMessage = "La cantidad es obligatoria.")]
    [Range(1, 1000, ErrorMessage = "La cantidad debe estar entre 1 y 1000.")]
    public int? Cantidad { get; set; } = 1;

    [Display(Name = "Precio unitario")]
    [Required(ErrorMessage = "El precio es obligatorio.")]
    [Range(typeof(decimal), "0", "1000000", ErrorMessage = "Precio inválido.")]
    public decimal? PrecioUnitario { get; set; }

    public decimal Total { get; set; }

    [JsonPropertyName("libro")]
    public string? TituloLibro { get; set; }

    [JsonPropertyName("cliente")]
    public string? NombreCliente { get; set; }
}

public class Login
{
    [Display(Name = "Usuario")]
    [Required(ErrorMessage = "Ingrese el usuario.")]
    public string? Usuario { get; set; }

    [Display(Name = "Clave")]
    [Required(ErrorMessage = "Ingrese la clave.")]
    [DataType(DataType.Password)]
    public string? Clave { get; set; }

    public string? UrlRetorno { get; set; }
}
