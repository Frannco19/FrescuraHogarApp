namespace Application.Interfaces;

/// <summary>Permite cambiar el algoritmo de hash sin tocar los servicios.</summary>
public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}
