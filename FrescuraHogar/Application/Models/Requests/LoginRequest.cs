using System.ComponentModel.DataAnnotations;

namespace Application.Models.Requests;

public class LoginRequest
{
    [Required(ErrorMessage = "El email es obligatorio.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    public string Password { get; set; } = "";
}
