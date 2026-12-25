using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Entities;

public class Usuario : AuditableEntity
{
    public string NombreUsuario { get; private set; } = null!;
    public string Email { get; private set; } = null!;

    /// <summary>Hash de la contraseña. La contraseña original nunca llega al dominio.</summary>
    public string PasswordHash { get; private set; } = null!;

    public Rol Rol { get; private set; }

    private Usuario()
    {
    }

    public Usuario(string nombreUsuario, string email, string passwordHash, Rol rol)
    {
        NombreUsuario = ValidacionException.TextoObligatorio(nombreUsuario, "El nombre de usuario");
        Email = ValidacionException.TextoObligatorio(email, "El email").ToLowerInvariant();
        CambiarPasswordHash(passwordHash);
        CambiarRol(rol);
    }

    public void CambiarPasswordHash(string passwordHash)
    {
        PasswordHash = ValidacionException.TextoObligatorio(passwordHash, "La contraseña");
    }

    public void CambiarRol(Rol rol)
    {
        if (!Enum.IsDefined(rol))
            throw new ValidacionException("El rol no es válido.");

        Rol = rol;
    }
}
