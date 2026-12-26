using Application.Interfaces;
using Application.Models.Requests;
using Application.Models.Responses;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Application.Services;

/// <summary>Entradas, salidas y ajustes. El stock y su movimiento se guardan juntos.</summary>
public class StockService : IStockService
{
    private readonly IProductRepository _productRepository;
    private readonly ISupplierRepository _supplierRepository;
    private readonly IStockMovementRepository _stockMovementRepository;
    private readonly IUnitOfWork _unitOfWork;

    public StockService(
        IProductRepository productRepository,
        ISupplierRepository supplierRepository,
        IStockMovementRepository stockMovementRepository,
        IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _supplierRepository = supplierRepository;
        _stockMovementRepository = stockMovementRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<StockChangeResponse> RegisterEntry(int productId, StockEntryRequest request, int userId)
    {
        if (request.SupplierId is not null)
            await EnsureSupplierIsActive(request.SupplierId.Value);

        // Si otra persona movió el mismo producto, se repite con el stock actualizado.
        return await _unitOfWork.ExecuteWithRetryAsync(() => Register(productId, product =>
            product.RegisterEntry(RoundQuantity(request.Quantity), userId, request.Reason, request.SupplierId)));
    }

    public async Task<StockChangeResponse> RegisterExit(int productId, StockExitRequest request, int userId)
    {
        return await _unitOfWork.ExecuteWithRetryAsync(() => Register(productId, product =>
            product.RegisterExit(RoundQuantity(request.Quantity), userId, request.Reason)));
    }

    public async Task<StockChangeResponse> RegisterAdjustment(
        int productId, StockAdjustmentRequest request, int userId)
    {
        // Sin reintento a propósito: si hubo una venta en el medio, el recuento quedó viejo
        // y aplicarlo la borraría. Responde 409 para que la persona vuelva a contar.
        return await Register(productId, product =>
            product.RegisterAdjustment(RoundQuantity(request.CountedStock!.Value), userId, request.Reason));
    }

    public async Task<PagedResponse<StockMovementResponse>> GetMovements(int productId, PageRequest request)
    {
        await FindProduct(productId);
        var (items, total) = await _stockMovementRepository.GetByProduct(
            productId, request.Page, request.PageSize);

        return new PagedResponse<StockMovementResponse>
        {
            Items = items.Select(StockMovementResponse.From).ToList(),
            Total = total,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }

    public async Task<List<ProductResponse>> GetLowStock()
    {
        var products = await _productRepository.GetLowStock();
        return products.Select(product => ProductResponse.From(product, product.Category!.Name)).ToList();
    }

    private async Task<StockChangeResponse> Register(int productId, Func<Product, StockMovement> change)
    {
        var product = await FindProduct(productId);

        if (!product.IsActive)
            throw new DomainValidationException($"El producto {product.Name} está desactivado.");

        var movement = change(product);
        _stockMovementRepository.Add(movement);
        await _unitOfWork.SaveChangesAsync();

        return StockChangeResponse.From(product, movement);
    }

    private async Task<Product> FindProduct(int id)
    {
        return await _productRepository.Get(id) ?? throw new EntityNotFoundException("el producto", id);
    }

    private async Task EnsureSupplierIsActive(int id)
    {
        var supplier = await _supplierRepository.Get(id) ?? throw new EntityNotFoundException("el proveedor", id);

        if (!supplier.IsActive)
            throw new DomainValidationException($"El proveedor {supplier.BusinessName} está desactivado.");
    }

    /// <summary>Hasta 3 decimales, para productos que se venden por peso o por litro.</summary>
    private static decimal RoundQuantity(decimal quantity) =>
        Math.Round(quantity, 3, MidpointRounding.AwayFromZero);
}
