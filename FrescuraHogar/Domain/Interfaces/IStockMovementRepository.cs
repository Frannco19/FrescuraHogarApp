using Domain.Entities;

namespace Domain.Interfaces;

/// <summary>Solo agrega y consulta: los movimientos no se editan ni se borran.</summary>
public interface IStockMovementRepository
{
    void Add(StockMovement item);
    Task<List<StockMovement>> GetByProduct(int productId);
}
