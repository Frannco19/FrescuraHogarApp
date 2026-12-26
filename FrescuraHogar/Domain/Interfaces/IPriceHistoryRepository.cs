using Domain.Entities;

namespace Domain.Interfaces;

/// <summary>Solo agrega y consulta: el historial no se edita ni se borra.</summary>
public interface IPriceHistoryRepository
{
    void Add(PriceHistory item);
    Task<List<PriceHistory>> GetByProduct(int productId);
}
