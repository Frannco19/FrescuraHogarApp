using Application.Interfaces;
using Application.Models.Requests;
using Application.Models.Responses;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Application.Services;

/// <summary>
/// Costos por proveedor y precio de venta. Cada cambio se guarda junto con su registro
/// en el historial, en la misma transacción.
/// </summary>
public class PriceService : IPriceService
{
    private const decimal MaxSalePrice = 999_999_999;

    private readonly IProductRepository _productRepository;
    private readonly ISupplierRepository _supplierRepository;
    private readonly IProductSupplierRepository _productSupplierRepository;
    private readonly IPriceHistoryRepository _priceHistoryRepository;
    private readonly IExchangeRateService _exchangeRateService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly Dictionary<PricingStrategyType, IPricingStrategy> _strategies;

    public PriceService(
        IProductRepository productRepository,
        ISupplierRepository supplierRepository,
        IProductSupplierRepository productSupplierRepository,
        IPriceHistoryRepository priceHistoryRepository,
        IExchangeRateService exchangeRateService,
        IUnitOfWork unitOfWork,
        IEnumerable<IPricingStrategy> strategies)
    {
        _productRepository = productRepository;
        _supplierRepository = supplierRepository;
        _productSupplierRepository = productSupplierRepository;
        _priceHistoryRepository = priceHistoryRepository;
        _exchangeRateService = exchangeRateService;
        _unitOfWork = unitOfWork;
        _strategies = strategies.ToDictionary(strategy => strategy.Type);
    }

    public async Task<ProductPricesResponse> GetPrices(int productId)
    {
        return await BuildResponse(await FindProduct(productId));
    }

    public async Task<List<PriceHistoryResponse>> GetHistory(int productId)
    {
        await FindProduct(productId);
        var history = await _priceHistoryRepository.GetByProduct(productId);
        return history.Select(PriceHistoryResponse.From).ToList();
    }

    public async Task<ProductPricesResponse> SetSupplierCost(
        int productId, int supplierId, SupplierCostRequest request, int userId)
    {
        var product = await FindProduct(productId);
        await EnsureSupplierIsActive(supplierId);
        await EnsureSupplierCodeIsAvailable(productId, supplierId, request.SupplierCode);

        var cost = RoundMoney(request.Cost);
        var productSuppliers = await _productSupplierRepository.GetByProduct(productId);
        var productSupplier = productSuppliers.Find(ps => ps.SupplierId == supplierId);

        if (productSupplier is null)
        {
            productSupplier = new ProductSupplier(
                productId, supplierId, request.SupplierCode, cost, request.Currency);
            _productSupplierRepository.Add(productSupplier);
            _priceHistoryRepository.Add(
                productSupplier.RegisterInitialCost(userId, ChangeSource.Manual, request.Reason));
        }
        else
        {
            productSupplier.Activate();
            productSupplier.ChangeSupplierCode(request.SupplierCode);
            AddToHistory(productSupplier.UpdateCost(
                cost, request.Currency, userId, ChangeSource.Manual, request.Reason));
        }

        // El primer proveedor de un producto queda como preferido.
        if (!productSuppliers.Exists(ps => ps.IsPreferred))
            productSupplier.MarkAsPreferred();

        if (productSupplier.IsPreferred)
            RecalculateSalePrice(product, productSupplier, await GetRateToCalculate(product, productSupplier),
                userId, ChangeSource.Manual, request.Reason ?? "Cambio de costo");

        await _unitOfWork.SaveChangesAsync();
        return await BuildResponse(product);
    }

    public async Task<ProductPricesResponse> SetPreferredSupplier(int productId, int supplierId, int userId)
    {
        var product = await FindProduct(productId);
        await EnsureSupplierIsActive(supplierId);

        var productSuppliers = await _productSupplierRepository.GetByProduct(productId);
        var newPreferred = FindActive(productSuppliers, supplierId);

        // Antes de abrir la transacción, para no tenerla esperando a un servicio externo.
        var exchangeRate = await GetRateToCalculate(product, newPreferred);

        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            // La base admite un solo preferido: primero se guarda la baja del anterior.
            productSuppliers.Find(ps => ps.IsPreferred)?.RemovePreference();
            await _unitOfWork.SaveChangesAsync();

            newPreferred.MarkAsPreferred();
            RecalculateSalePrice(product, newPreferred, exchangeRate,
                userId, ChangeSource.Manual, "Cambio de proveedor preferido");
            await _unitOfWork.SaveChangesAsync();
        });

        return await BuildResponse(product);
    }

    public async Task<ProductPricesResponse> RemoveSupplier(int productId, int supplierId)
    {
        var product = await FindProduct(productId);
        var productSupplier = FindActive(
            await _productSupplierRepository.GetByProduct(productId), supplierId);

        if (productSupplier.IsPreferred && product.PricingStrategy != PricingStrategyType.Manual)
            throw new DomainValidationException(
                "El precio de venta se calcula con el costo de este proveedor. " +
                "Elegí otro proveedor preferido o pasá el precio a manual.");

        productSupplier.RemovePreference();
        productSupplier.Deactivate();
        await _unitOfWork.SaveChangesAsync();

        return await BuildResponse(product);
    }

    public async Task<ProductPricesResponse> SetSalePrice(int productId, SalePriceRequest request, int userId)
    {
        var product = await FindProduct(productId);
        var strategy = request.Strategy!.Value;
        var value = RoundMoney(request.Value);

        product.SetPricingStrategy(strategy, value);

        if (strategy == PricingStrategyType.Manual)
        {
            AddToHistory(product.UpdateSalePrice(value, userId, ChangeSource.Manual, request.Reason));
        }
        else
        {
            var productSuppliers = await _productSupplierRepository.GetByProduct(productId);
            var preferred = productSuppliers.Find(ps => ps.IsPreferred)
                ?? throw new DomainValidationException(
                    "Para calcular el precio, primero cargá el costo de un proveedor.");

            RecalculateSalePrice(product, preferred, await GetRateToCalculate(product, preferred),
                userId, ChangeSource.Manual, request.Reason ?? "Cambio de estrategia de precio");
        }

        await _unitOfWork.SaveChangesAsync();
        return await BuildResponse(product);
    }

    public async Task<PriceRecalculationResponse> RecalculateDollarPrices(int userId)
    {
        var exchangeRate = await _exchangeRateService.GetCurrent();

        return await _unitOfWork.ExecuteWithRetryAsync(async () =>
        {
            var updated = new List<UpdatedPriceResponse>();

            foreach (var productSupplier in await _productSupplierRepository.GetPreferredInDollars())
            {
                var product = productSupplier.Product!;
                var previousPrice = product.SalePrice;

                RecalculateSalePrice(product, productSupplier, exchangeRate,
                    userId, ChangeSource.Api, "Cambio de cotización del dólar");

                if (product.SalePrice != previousPrice)
                    updated.Add(new UpdatedPriceResponse(
                        product.Id, product.Name, previousPrice, product.SalePrice));
            }

            await _unitOfWork.SaveChangesAsync();
            return new PriceRecalculationResponse { ExchangeRate = exchangeRate, UpdatedProducts = updated };
        });
    }

    /// <summary>Polimorfismo: cada estrategia sabe calcular su precio, sin ningún if por tipo.</summary>
    /// <param name="exchangeRate">Null si no hace falta convertir: ver GetRateToCalculate.</param>
    private void RecalculateSalePrice(
        Product product,
        ProductSupplier preferred,
        ExchangeRateResponse? exchangeRate,
        int userId,
        ChangeSource source,
        string reason)
    {
        var strategy = _strategies[product.PricingStrategy];
        var cost = preferred.Cost * (exchangeRate?.Rate ?? 1);
        var newPrice = RoundMoney(strategy.Calculate(cost, product.StrategyValue, product.SalePrice));

        if (newPrice > MaxSalePrice)
            throw new DomainValidationException(
                $"El precio calculado para {product.Name} es demasiado alto. Revisá el costo, la moneda y la estrategia.");

        // Un producto nuevo con precio manual todavía vale 0, y no hay nada que cambiar.
        if (newPrice != product.SalePrice)
            AddToHistory(product.UpdateSalePrice(newPrice, userId, source, reason, exchangeRate?.Rate));
    }

    /// <summary>
    /// Pide la cotización solo si hace falta: con costo en pesos o precio manual se puede
    /// trabajar aunque el servicio del dólar esté caído.
    /// </summary>
    private async Task<ExchangeRateResponse?> GetRateToCalculate(Product product, ProductSupplier preferred)
    {
        return preferred.Currency == Currency.USD && product.PricingStrategy != PricingStrategyType.Manual
            ? await _exchangeRateService.GetCurrent()
            : null;
    }

    /// <summary>Para consultar costos, la falta de cotización no es un error.</summary>
    private async Task<ExchangeRateResponse?> GetRateToCompare(List<ProductSupplier> productSuppliers)
    {
        if (!productSuppliers.Exists(ps => ps.Currency == Currency.USD))
            return null;

        try
        {
            return await _exchangeRateService.GetCurrent();
        }
        catch (ExternalServiceException)
        {
            return null;
        }
    }

    private void AddToHistory(PriceHistory? change)
    {
        if (change is not null)
            _priceHistoryRepository.Add(change);
    }

    private async Task<ProductPricesResponse> BuildResponse(Product product)
    {
        var productSuppliers = await _productSupplierRepository.GetByProduct(product.Id);
        var active = productSuppliers.FindAll(ps => ps.IsActive);

        return ProductPricesResponse.From(product, active, await GetRateToCompare(active));
    }

    private async Task<Product> FindProduct(int id)
    {
        return await _productRepository.Get(id) ?? throw new EntityNotFoundException("el producto", id);
    }

    private static ProductSupplier FindActive(List<ProductSupplier> productSuppliers, int supplierId)
    {
        return productSuppliers.Find(ps => ps.SupplierId == supplierId && ps.IsActive)
            ?? throw new EntityNotFoundException("en este producto el proveedor", supplierId);
    }

    private async Task EnsureSupplierIsActive(int id)
    {
        var supplier = await _supplierRepository.Get(id) ?? throw new EntityNotFoundException("el proveedor", id);

        if (!supplier.IsActive)
            throw new DomainValidationException($"El proveedor {supplier.BusinessName} está desactivado.");
    }

    private async Task EnsureSupplierCodeIsAvailable(int productId, int supplierId, string supplierCode)
    {
        var existing = await _productSupplierRepository.GetBySupplierCode(supplierId, supplierCode);

        if (existing is not null && existing.ProductId != productId)
            throw new DuplicateEntityException(
                $"El proveedor ya usa el código {existing.SupplierCode} para {existing.Product!.Name}.");
    }

    private static decimal RoundMoney(decimal amount) => Math.Round(amount, 2, MidpointRounding.AwayFromZero);
}
