namespace Domain.Exceptions;

/// <summary>Ya existe un registro con un dato que debe ser único.</summary>
public class DuplicateEntityException : DomainException
{
    public DuplicateEntityException(string message) : base(message)
    {
    }
}
