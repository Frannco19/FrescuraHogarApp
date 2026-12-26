using System.ComponentModel.DataAnnotations;

namespace Application.Models.Requests;

/// <summary>
/// Datos para crear o modificar un producto. No incluye el stock ni el precio, porque
/// tienen sus propias operaciones, que dejan registro de cada cambio.
/// </summary>
public class ProductRequest
{
    [Required(ErrorMessage = "El código interno es obligatorio.")]
    [StringLength(50, ErrorMessage = "El código interno admite hasta 50 caracteres.")]
    public string InternalCode { get; set; } = "";

    [StringLength(50, ErrorMessage = "El código de barras admite hasta 50 caracteres.")]
    public string? Barcode { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(200, ErrorMessage = "El nombre admite hasta 200 caracteres.")]
    public string Name { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "La categoría es obligatoria.")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "La unidad de medida es obligatoria.")]
    [StringLength(20, ErrorMessage = "La unidad de medida admite hasta 20 caracteres.")]
    public string UnitOfMeasure { get; set; } = "";

    [Range(0, 999_999_999, ErrorMessage = "El stock mínimo debe estar entre 0 y 999.999.999.")]
    public decimal MinimumStock { get; set; }
}
