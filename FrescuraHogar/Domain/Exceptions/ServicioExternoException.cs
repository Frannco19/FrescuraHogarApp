namespace Domain.Exceptions;

/// <summary>Un servicio de terceros (por ejemplo, la cotización del dólar) no está disponible.</summary>
public class ServicioExternoException : DomainException
{
    public ServicioExternoException(string servicio, Exception? innerException = null)
        : base($"El servicio {servicio} no está disponible.", innerException)
    {
    }
}
