namespace Domain.Exceptions;

/// <summary>Un dato no cumple las reglas del negocio.</summary>
public class ValidacionException : DomainException
{
    public ValidacionException(string message) : base(message)
    {
    }

    /// <summary>Devuelve el texto sin espacios sobrantes, o falla si está vacío.</summary>
    public static string TextoObligatorio(string? valor, string campo)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ValidacionException($"{campo} es obligatorio.");

        return valor.Trim();
    }

    public static decimal NoNegativo(decimal valor, string campo)
    {
        if (valor < 0)
            throw new ValidacionException($"{campo} no puede ser negativo.");

        return valor;
    }

    public static decimal MayorQueCero(decimal valor, string campo)
    {
        if (valor <= 0)
            throw new ValidacionException($"{campo} debe ser mayor que cero.");

        return valor;
    }
}
