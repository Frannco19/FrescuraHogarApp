using Domain.Entities;
using Domain.Enums;

namespace Application.Models.Responses;

/// <summary>Datos de un usuario que se pueden mostrar. Nunca incluye el hash de la contraseña.</summary>
public class UserResponse
{
    public required int Id { get; init; }
    public required string Username { get; init; }
    public required string Email { get; init; }
    public required Role Role { get; init; }
    public required bool IsActive { get; init; }

    public static UserResponse From(User user) => new()
    {
        Id = user.Id,
        Username = user.Username,
        Email = user.Email,
        Role = user.Role,
        IsActive = user.IsActive
    };
}
