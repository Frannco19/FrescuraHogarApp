using Domain.Entities;

namespace Domain.Interfaces;

/// <summary>Solo agrega y consulta: los movimientos no se editan ni se borran.</summary>
public interface IMovimientoStockRepository
{
    void Add(MovimientoStock item);
    Task<List<MovimientoStock>> GetByProducto(int productoId);
}
