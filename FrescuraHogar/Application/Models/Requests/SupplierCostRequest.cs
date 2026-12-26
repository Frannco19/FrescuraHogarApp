using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.Models.Requests;

/// <summary>Costo y código con los que un proveedor vende un producto.</summary>
public class SupplierCostRequest
{
    /// <summary>Código que usa el proveedor en su lista de precios.</summary>
    [Required(ErrorMessage = "El código del proveedor es obligatorio.")]
    [StringLength(50, ErrorMessage = "El código del proveedor admite hasta 50 caracteres.")]
    public string SupplierCode { get; set; } = "";

    [Range(0.01, 999_999_999, ErrorMessage = "El costo debe estar entre 0,01 y 999.999.999.")]
    public decimal Cost { get; set; }

    public Currency Currency { get; set; } = Currency.ARS;

    [StringLength(500, ErrorMessage = "El motivo admite hasta 500 caracteres.")]
    public string? Reason { get; set; }
}
