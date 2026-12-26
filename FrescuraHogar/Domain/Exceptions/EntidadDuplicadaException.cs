namespace Domain.Exceptions;

/// <summary>Ya existe un registro con un dato que debe ser único.</summary>
public class EntidadDuplicadaException : DomainException
{
    public EntidadDuplicadaException(string message) : base(message)
    {
    }
}
