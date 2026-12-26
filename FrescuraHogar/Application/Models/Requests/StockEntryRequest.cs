using System.ComponentModel.DataAnnotations;

namespace Application.Models.Requests;

/// <summary>Mercadería que entra, por ejemplo una compra.</summary>
public class StockEntryRequest
{
    [Range(0.001, 1_000_000, ErrorMessage = "La cantidad debe estar entre 0,001 y 1.000.000.")]
    public decimal Quantity { get; set; }

    /// <summary>Opcional: proveedor que entregó la mercadería.</summary>
    public int? SupplierId { get; set; }

    [StringLength(500, ErrorMessage = "El motivo admite hasta 500 caracteres.")]
    public string? Reason { get; set; }
}
