using Domain.Entities;

namespace Domain.Interfaces;

/// <summary>Solo agrega y consulta: el historial no se edita ni se borra.</summary>
public interface IHistorialPrecioRepository
{
    void Add(HistorialPrecio item);
    Task<List<HistorialPrecio>> GetByProducto(int productoId);
}
