namespace Domain.Exceptions;

/// <summary>Un servicio de terceros (por ejemplo, la cotización del dólar) no está disponible.</summary>
public class ExternalServiceException : DomainException
{
    public ExternalServiceException(string serviceName, Exception? innerException = null)
        : base($"El servicio {serviceName} no está disponible.", innerException)
    {
    }
}
