using System.ComponentModel.DataAnnotations;

namespace Application.Models.Requests;

/// <summary>Datos para crear o modificar una categoría.</summary>
public class CategoryRequest
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre admite hasta 100 caracteres.")]
    public string Name { get; set; } = "";

    [StringLength(500, ErrorMessage = "La descripción admite hasta 500 caracteres.")]
    public string? Description { get; set; }
}
