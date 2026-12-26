using Domain.Entities;

namespace Domain.Interfaces;

/// <summary>Solo agrega y consulta: los movimientos no se editan ni se borran.</summary>
public interface IStockMovementRepository
{
    void Add(StockMovement item);

    /// <summary>Página de movimientos, del más nuevo al más viejo, y total de resultados.</summary>
    Task<(List<StockMovement> Items, int Total)> GetByProduct(int productId, int page, int pageSize);
}
