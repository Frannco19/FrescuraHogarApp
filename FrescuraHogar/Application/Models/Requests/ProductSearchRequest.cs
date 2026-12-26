namespace Application.Models.Requests;

/// <summary>Filtros y página del listado de productos.</summary>
public class ProductSearchRequest : PageRequest
{
    public int? CategoryId { get; set; }

    /// <summary>Parte del nombre o del código interno, o el código de barras completo.</summary>
    public string? Search { get; set; }

    public bool IncludeInactive { get; set; }
}
