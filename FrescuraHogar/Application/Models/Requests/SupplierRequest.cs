using System.ComponentModel.DataAnnotations;

namespace Application.Models.Requests;

/// <summary>Datos para crear o modificar un proveedor.</summary>
public class SupplierRequest
{
    [Required(ErrorMessage = "La razón social es obligatoria.")]
    [StringLength(200, ErrorMessage = "La razón social admite hasta 200 caracteres.")]
    public string BusinessName { get; set; } = "";

    /// <summary>Con o sin guiones: 30-12345678-9 o 30123456789.</summary>
    [Required(ErrorMessage = "El CUIT es obligatorio.")]
    public string Cuit { get; set; } = "";

    [EmailAddress(ErrorMessage = "El email no es válido.")]
    [StringLength(200, ErrorMessage = "El email admite hasta 200 caracteres.")]
    public string? Email { get; set; }

    [StringLength(50, ErrorMessage = "El teléfono admite hasta 50 caracteres.")]
    public string? Phone { get; set; }
}
