namespace Domain.Entities;

/// <summary>Campos comunes a todas las tablas.</summary>
public abstract class BaseEntity
{
    public int Id { get; protected set; }
    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
}
