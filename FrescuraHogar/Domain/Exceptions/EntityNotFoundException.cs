namespace Domain.Exceptions;

/// <summary>Se pidió un registro que no existe.</summary>
public class EntityNotFoundException : DomainException
{
    public EntityNotFoundException(string entity, object id)
        : base($"No se encontró {entity} con identificador {id}.")
    {
    }
}
