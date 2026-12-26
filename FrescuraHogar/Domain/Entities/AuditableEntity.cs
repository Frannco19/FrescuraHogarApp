namespace Domain.Entities;

/// <summary>Entidades que se pueden editar y dar de baja sin borrarlas.</summary>
public abstract class AuditableEntity : BaseEntity
{
    public DateTime? UpdatedAt { get; protected set; }
    public bool IsActive { get; private set; } = true;

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;
}
