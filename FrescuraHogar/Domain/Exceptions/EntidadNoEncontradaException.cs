namespace Domain.Exceptions;

/// <summary>Se pidió un registro que no existe.</summary>
public class EntidadNoEncontradaException : DomainException
{
    public EntidadNoEncontradaException(string entidad, object id)
        : base($"No se encontró {entidad} con identificador {id}.")
    {
    }
}
