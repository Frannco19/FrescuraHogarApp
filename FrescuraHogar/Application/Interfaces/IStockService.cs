using Application.Models.Requests;
using Application.Models.Responses;

namespace Application.Interfaces;

public interface IStockService
{
    Task<StockChangeResponse> RegisterEntry(int productId, StockEntryRequest request, int userId);
    Task<StockChangeResponse> RegisterExit(int productId, StockExitRequest request, int userId);
    Task<StockChangeResponse> RegisterAdjustment(int productId, StockAdjustmentRequest request, int userId);

    /// <summary>Movimientos de un producto, del más nuevo al más viejo.</summary>
    Task<PagedResponse<StockMovementResponse>> GetMovements(int productId, PageRequest request);

    /// <summary>Productos activos que llegaron a su stock mínimo.</summary>
    Task<List<ProductResponse>> GetLowStock();
}
