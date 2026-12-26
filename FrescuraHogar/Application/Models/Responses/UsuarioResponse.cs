using Domain.Entities;
using Domain.Enums;

namespace Application.Models.Responses;

/// <summary>Datos de un usuario que se pueden mostrar. Nunca incluye el hash de la contraseña.</summary>
public class UsuarioResponse
{
    public required int Id { get; init; }
    public required string NombreUsuario { get; init; }
    public required string Email { get; init; }
    public required Rol Rol { get; init; }
    public required bool Activo { get; init; }

    public static UsuarioResponse Desde(Usuario usuario) => new()
    {
        Id = usuario.Id,
        NombreUsuario = usuario.NombreUsuario,
        Email = usuario.Email,
        Rol = usuario.Rol,
        Activo = usuario.Activo
    };
}
