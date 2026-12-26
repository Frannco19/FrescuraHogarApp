using System.Text;

namespace Infrastructure.Services;

public class AuthenticationServiceOptions
{
    public const string Seccion = "AuthenticationService";

    public string Issuer { get; set; } = "";
    public string Audience { get; set; } = "";

    /// <summary>Clave que firma los tokens. Va en User Secrets o en variables de entorno, nunca en el repositorio.</summary>
    public string SecretForKey { get; set; } = "";

    // HMAC-SHA256 necesita una clave de 32 bytes o más.
    public bool TieneClaveValida => Encoding.UTF8.GetByteCount(SecretForKey) >= 32;
}
