using System.ComponentModel.DataAnnotations;

namespace Application.Models.Requests;

/// <summary>Filtros y página del listado de productos.</summary>
public class ProductSearchRequest
{
    public int? CategoryId { get; set; }

    /// <summary>Parte del nombre o del código interno, o el código de barras completo.</summary>
    public string? Search { get; set; }

    public bool IncludeInactive { get; set; }

    [Range(1, 1_000_000, ErrorMessage = "La página debe ser 1 o mayor.")]
    public int Page { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "El tamaño de página debe estar entre 1 y 100.")]
    public int PageSize { get; set; } = 20;
}
