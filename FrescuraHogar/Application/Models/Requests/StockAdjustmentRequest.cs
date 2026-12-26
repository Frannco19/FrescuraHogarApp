using System.ComponentModel.DataAnnotations;

namespace Application.Models.Requests;

/// <summary>Corrige el stock según un recuento físico.</summary>
public class StockAdjustmentRequest
{
    /// <summary>Lo que hay realmente en el estante, no la diferencia.</summary>
    // Nullable: si falta el dato se rechaza, en lugar de dejar el stock en 0.
    [Required(ErrorMessage = "El stock contado es obligatorio.")]
    [Range(0, 1_000_000, ErrorMessage = "El stock contado debe estar entre 0 y 1.000.000.")]
    public decimal? CountedStock { get; set; }

    [Required(ErrorMessage = "El motivo del ajuste es obligatorio.")]
    [StringLength(500, ErrorMessage = "El motivo admite hasta 500 caracteres.")]
    public string Reason { get; set; } = "";
}
