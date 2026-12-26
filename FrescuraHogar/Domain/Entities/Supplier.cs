using Domain.Exceptions;

namespace Domain.Entities;

public class Supplier : AuditableEntity
{
    public string BusinessName { get; private set; } = null!;

    /// <summary>Se guarda solo con números, sin guiones.</summary>
    public string Cuit { get; private set; } = null!;

    public string? Email { get; private set; }
    public string? Phone { get; private set; }

    private Supplier()
    {
    }

    public Supplier(string businessName, string cuit, string? email = null, string? phone = null)
    {
        UpdateDetails(businessName, cuit, email, phone);
    }

    public void UpdateDetails(string businessName, string cuit, string? email, string? phone)
    {
        var newBusinessName = DomainValidationException.RequiredText(businessName, "La razón social");
        var newCuit = NormalizeCuit(cuit);

        BusinessName = newBusinessName;
        Cuit = newCuit;
        Email = email?.Trim();
        Phone = phone?.Trim();
    }

    private static string NormalizeCuit(string cuit)
    {
        var digits = DomainValidationException.RequiredText(cuit, "El CUIT")
            .Replace("-", "")
            .Replace(" ", "");

        if (digits.Length != 11 || !digits.All(char.IsAsciiDigit))
            throw new DomainValidationException("El CUIT debe tener 11 números.");

        return digits;
    }
}
