using Domain.Entities;

namespace Domain.Interfaces;

public interface IProductRepository : IBaseRepository<Product>
{
    /// <summary>Página de productos activos y total de resultados.</summary>
    Task<(List<Product> Items, int Total)> Search(int? categoryId, string? text, int page, int pageSize);

    Task<Product?> GetByInternalCode(string internalCode);
    Task<List<Product>> GetLowStock();
}
