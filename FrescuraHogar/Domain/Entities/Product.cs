using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Entities;

public class Product : AuditableEntity
{
    private readonly List<ProductSupplier> _suppliers = [];

    public string InternalCode { get; private set; } = null!;
    public string? Barcode { get; private set; }
    public string Name { get; private set; } = null!;
    public string UnitOfMeasure { get; private set; } = null!;

    public int CategoryId { get; private set; }
    public Category? Category { get; private set; }

    public decimal SalePrice { get; private set; }
    public PricingStrategyType PricingStrategy { get; private set; } = PricingStrategyType.Manual;

    /// <summary>Porcentaje o monto que usa la estrategia. Vale 0 si el precio es manual.</summary>
    public decimal StrategyValue { get; private set; }

    /// <summary>Solo cambia con RegisterEntry, RegisterExit y RegisterAdjustment.</summary>
    public decimal CurrentStock { get; private set; }

    public decimal MinimumStock { get; private set; }
    public bool HasLowStock => CurrentStock <= MinimumStock;

    public IReadOnlyCollection<ProductSupplier> Suppliers => _suppliers;

    private Product()
    {
    }

    public Product(
        string internalCode,
        string name,
        int categoryId,
        string unitOfMeasure,
        decimal minimumStock = 0,
        string? barcode = null)
    {
        UpdateDetails(internalCode, name, categoryId, unitOfMeasure, minimumStock, barcode);
    }

    public void UpdateDetails(
        string internalCode,
        string name,
        int categoryId,
        string unitOfMeasure,
        decimal minimumStock,
        string? barcode)
    {
        // Primero se valida todo, para no dejar el producto a medio cambiar.
        var newInternalCode = DomainValidationException.RequiredText(internalCode, "El código interno");
        var newName = DomainValidationException.RequiredText(name, "El nombre");
        var newUnitOfMeasure = DomainValidationException.RequiredText(unitOfMeasure, "La unidad de medida");
        var newMinimumStock = DomainValidationException.NotNegative(minimumStock, "El stock mínimo");

        InternalCode = newInternalCode;
        Name = newName;
        CategoryId = categoryId;
        UnitOfMeasure = newUnitOfMeasure;
        MinimumStock = newMinimumStock;

        // Vacío se guarda como null: el código de barras es único, pero opcional.
        Barcode = string.IsNullOrWhiteSpace(barcode) ? null : barcode.Trim();
    }

    public StockMovement RegisterEntry(
        decimal quantity, int userId, string? reason = null, int? supplierId = null)
    {
        DomainValidationException.Positive(quantity, "La cantidad");

        CurrentStock += quantity;
        return new StockMovement(this, MovementType.Entry, quantity, userId, reason, supplierId);
    }

    public StockMovement RegisterExit(decimal quantity, int userId, string? reason = null)
    {
        DomainValidationException.Positive(quantity, "La cantidad");

        if (quantity > CurrentStock)
            throw new InsufficientStockException(Name, CurrentStock, quantity);

        CurrentStock -= quantity;
        return new StockMovement(this, MovementType.Exit, quantity, userId, reason);
    }

    /// <summary>Corrige el stock según un recuento físico. El motivo es obligatorio.</summary>
    public StockMovement RegisterAdjustment(decimal countedStock, int userId, string reason)
    {
        DomainValidationException.NotNegative(countedStock, "El stock contado");
        var adjustmentReason = DomainValidationException.RequiredText(reason, "El motivo del ajuste");

        var difference = countedStock - CurrentStock;
        if (difference == 0)
            throw new DomainValidationException("El stock contado es igual al actual: no hay nada que ajustar.");

        CurrentStock = countedStock;
        var type = difference > 0 ? MovementType.PositiveAdjustment : MovementType.NegativeAdjustment;
        return new StockMovement(this, type, Math.Abs(difference), userId, adjustmentReason);
    }

    public void SetPricingStrategy(PricingStrategyType strategy, decimal value = 0)
    {
        if (!Enum.IsDefined(strategy))
            throw new DomainValidationException("La estrategia de precio no es válida.");

        DomainValidationException.NotNegative(value, "El valor de la estrategia");

        PricingStrategy = strategy;
        StrategyValue = strategy == PricingStrategyType.Manual ? 0 : value;
    }

    /// <summary>Cambia el precio de venta, siempre en pesos.</summary>
    /// <returns>El registro para el historial, o null si el precio no cambió.</returns>
    public PriceHistory? UpdateSalePrice(
        decimal newPrice,
        int userId,
        ChangeSource source,
        string? reason = null,
        decimal? exchangeRateUsed = null)
    {
        DomainValidationException.Positive(newPrice, "El precio de venta");

        if (newPrice == SalePrice)
            return null;

        var history = PriceHistory.ForSale(
            this, SalePrice, newPrice, userId, source, reason, exchangeRateUsed);

        SalePrice = newPrice;
        return history;
    }
}
