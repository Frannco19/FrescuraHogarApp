using Domain.Entities;

namespace Domain.Interfaces;

public interface IProductRepository : IBaseRepository<Product>
{
    /// <summary>Página de productos y total de resultados.</summary>
    Task<(List<Product> Items, int Total)> Search(
        int? categoryId, string? text, bool includeInactive, int page, int pageSize);

    Task<Product?> GetWithCategory(int id);

    Task<Product?> GetByInternalCode(string internalCode);
    Task<List<Product>> GetByInternalCodes(List<string> internalCodes);
    Task<Product?> GetByBarcode(string barcode);
    Task<List<Product>> GetLowStock();
}
