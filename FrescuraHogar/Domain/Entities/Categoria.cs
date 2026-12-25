using Domain.Exceptions;

namespace Domain.Entities;

public class Categoria : AuditableEntity
{
    public string Nombre { get; private set; } = null!;
    public string? Descripcion { get; private set; }

    // EF Core necesita un constructor sin parámetros.
    private Categoria()
    {
    }

    public Categoria(string nombre, string? descripcion = null)
    {
        ActualizarDatos(nombre, descripcion);
    }

    public void ActualizarDatos(string nombre, string? descripcion)
    {
        Nombre = ValidacionException.TextoObligatorio(nombre, "El nombre");
        Descripcion = descripcion?.Trim();
    }
}
