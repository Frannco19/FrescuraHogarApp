namespace Domain.Entities;

/// <summary>Entidades que se pueden editar y dar de baja sin borrarlas.</summary>
public abstract class AuditableEntity : BaseEntity
{
    public DateTime? FechaModificacion { get; protected set; }
    public bool Activo { get; private set; } = true;

    public void Activar() => Activo = true;

    public void Desactivar() => Activo = false;
}
