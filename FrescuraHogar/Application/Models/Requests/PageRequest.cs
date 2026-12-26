using System.ComponentModel.DataAnnotations;

namespace Application.Models.Requests;

/// <summary>Qué página de un listado se pide.</summary>
public class PageRequest
{
    [Range(1, 1_000_000, ErrorMessage = "La página debe ser 1 o mayor.")]
    public int Page { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "El tamaño de página debe estar entre 1 y 100.")]
    public int PageSize { get; set; } = 20;
}
