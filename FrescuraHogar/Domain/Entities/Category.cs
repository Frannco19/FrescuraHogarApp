using Domain.Exceptions;

namespace Domain.Entities;

public class Category : AuditableEntity
{
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }

    // EF Core necesita un constructor sin parámetros.
    private Category()
    {
    }

    public Category(string name, string? description = null)
    {
        UpdateDetails(name, description);
    }

    public void UpdateDetails(string name, string? description)
    {
        Name = DomainValidationException.RequiredText(name, "El nombre");
        Description = description?.Trim();
    }
}
