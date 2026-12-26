namespace Domain.Exceptions;

/// <summary>Un dato no cumple las reglas del negocio.</summary>
public class DomainValidationException : DomainException
{
    public DomainValidationException(string message) : base(message)
    {
    }

    /// <summary>Devuelve el texto sin espacios sobrantes, o falla si está vacío.</summary>
    public static string RequiredText(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainValidationException($"{fieldName} es obligatorio.");

        return value.Trim();
    }

    public static decimal NotNegative(decimal value, string fieldName)
    {
        if (value < 0)
            throw new DomainValidationException($"{fieldName} no puede ser negativo.");

        return value;
    }

    public static decimal Positive(decimal value, string fieldName)
    {
        if (value <= 0)
            throw new DomainValidationException($"{fieldName} debe ser mayor que cero.");

        return value;
    }
}
