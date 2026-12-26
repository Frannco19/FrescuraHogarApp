using Application.Models.Requests;
using Application.Models.Responses;

namespace Application.Interfaces;

public interface IPriceService
{
    /// <summary>Precio de venta y costos de cada proveedor, del más barato al más caro en pesos.</summary>
    Task<ProductPricesResponse> GetPrices(int productId);

    /// <summary>Cambios de costo y de venta, del más nuevo al más viejo.</summary>
    Task<List<PriceHistoryResponse>> GetHistory(int productId);

    /// <summary>Agrega el proveedor al producto o, si ya estaba, actualiza su costo.</summary>
    Task<ProductPricesResponse> SetSupplierCost(
        int productId, int supplierId, SupplierCostRequest request, int userId);

    Task<ProductPricesResponse> SetPreferredSupplier(int productId, int supplierId, int userId);

    Task<ProductPricesResponse> RemoveSupplier(int productId, int supplierId);

    Task<ProductPricesResponse> SetSalePrice(int productId, SalePriceRequest request, int userId);

    /// <summary>Actualiza los precios calculados sobre un costo en dólares con la cotización actual.</summary>
    Task<PriceRecalculationResponse> RecalculateDollarPrices(int userId);
}
