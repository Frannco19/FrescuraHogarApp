using Application.Interfaces;

namespace Infrastructure.Services;

public class BCryptPasswordHasher : IPasswordHasher
{
    /// <summary>Hash de un texto al azar, que ninguna contraseña real cumple.</summary>
    public static readonly string HashFalso = BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString());

    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);

    public bool Verificar(string password, string hash) => BCrypt.Net.BCrypt.Verify(password, hash);
}
