using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.Models.Requests;

public class CrearUsuarioRequest
{
    [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre de usuario admite hasta 100 caracteres.")]
    public string NombreUsuario { get; set; } = "";

    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "El email no es válido.")]
    [StringLength(200, ErrorMessage = "El email admite hasta 200 caracteres.")]
    public string Email { get; set; } = "";

    // BCrypt solo usa los primeros 72 bytes: por eso el máximo.
    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [StringLength(72, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 72 caracteres.")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "El rol es obligatorio: Admin o Empleado.")]
    public Rol? Rol { get; set; }
}
