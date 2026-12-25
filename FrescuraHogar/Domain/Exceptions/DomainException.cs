namespace Domain.Exceptions;

/// <summary>Base de todos los errores esperables del negocio.</summary>
public abstract class DomainException : Exception
{
    protected DomainException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
