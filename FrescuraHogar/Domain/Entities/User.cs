using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Entities;

public class User : AuditableEntity
{
    public string Username { get; private set; } = null!;
    public string Email { get; private set; } = null!;

    /// <summary>Hash de la contraseña. La contraseña original nunca llega al dominio.</summary>
    public string PasswordHash { get; private set; } = null!;

    public Role Role { get; private set; }

    private User()
    {
    }

    public User(string username, string email, string passwordHash, Role role)
    {
        Username = DomainValidationException.RequiredText(username, "El nombre de usuario");
        Email = DomainValidationException.RequiredText(email, "El email").ToLowerInvariant();
        ChangePasswordHash(passwordHash);
        ChangeRole(role);
    }

    public void ChangePasswordHash(string passwordHash)
    {
        PasswordHash = DomainValidationException.RequiredText(passwordHash, "La contraseña");
    }

    public void ChangeRole(Role role)
    {
        if (!Enum.IsDefined(role))
            throw new DomainValidationException("El rol no es válido.");

        Role = role;
    }
}
