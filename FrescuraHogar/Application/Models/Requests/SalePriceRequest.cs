using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.Models.Requests;

/// <summary>Cómo se define el precio de venta de un producto.</summary>
public class SalePriceRequest
{
    [Required(ErrorMessage = "La estrategia es obligatoria: Manual, PercentageMargin o FixedAmount.")]
    public PricingStrategyType? Strategy { get; set; }

    /// <summary>
    /// Manual: el precio de venta. PercentageMargin: el porcentaje que se suma al costo.
    /// FixedAmount: los pesos que se suman al costo.
    /// </summary>
    [Range(0, 999_999_999, ErrorMessage = "El valor debe estar entre 0 y 999.999.999.")]
    public decimal Value { get; set; }

    [StringLength(500, ErrorMessage = "El motivo admite hasta 500 caracteres.")]
    public string? Reason { get; set; }
}
