using Domain.Exceptions;

namespace Domain.Entities;

public class Proveedor : AuditableEntity
{
    public string RazonSocial { get; private set; } = null!;

    /// <summary>Se guarda solo con números, sin guiones.</summary>
    public string Cuit { get; private set; } = null!;

    public string? Email { get; private set; }
    public string? Telefono { get; private set; }

    private Proveedor()
    {
    }

    public Proveedor(string razonSocial, string cuit, string? email = null, string? telefono = null)
    {
        ActualizarDatos(razonSocial, cuit, email, telefono);
    }

    public void ActualizarDatos(string razonSocial, string cuit, string? email, string? telefono)
    {
        var nuevaRazonSocial = ValidacionException.TextoObligatorio(razonSocial, "La razón social");
        var nuevoCuit = NormalizarCuit(cuit);

        RazonSocial = nuevaRazonSocial;
        Cuit = nuevoCuit;
        Email = email?.Trim();
        Telefono = telefono?.Trim();
    }

    private static string NormalizarCuit(string cuit)
    {
        var numeros = ValidacionException.TextoObligatorio(cuit, "El CUIT")
            .Replace("-", "")
            .Replace(" ", "");

        if (numeros.Length != 11 || !numeros.All(char.IsAsciiDigit))
            throw new ValidacionException("El CUIT debe tener 11 números.");

        return numeros;
    }
}
