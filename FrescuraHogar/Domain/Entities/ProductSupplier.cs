using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Entities;

/// <summary>Costo, moneda y código con los que un proveedor vende un producto.</summary>
public class ProductSupplier : AuditableEntity
{
    public int ProductId { get; private set; }
    public Product? Product { get; private set; }

    public int SupplierId { get; private set; }
    public Supplier? Supplier { get; private set; }

    public string SupplierCode { get; private set; } = null!;

    /// <summary>Solo cambia con UpdateCost.</summary>
    public decimal Cost { get; private set; }

    public Currency Currency { get; private set; }

    /// <summary>Su costo es la base para calcular el precio de venta.</summary>
    public bool IsPreferred { get; private set; }

    private ProductSupplier()
    {
    }

    public ProductSupplier(
        int productId, int supplierId, string supplierCode, decimal cost, Currency currency)
    {
        ProductId = productId;
        SupplierId = supplierId;
        ChangeSupplierCode(supplierCode);
        Cost = DomainValidationException.Positive(cost, "El costo");
        Currency = ValidateCurrency(currency);
    }

    /// <summary>Primer registro del historial: el costo con el que se agregó el proveedor.</summary>
    public PriceHistory RegisterInitialCost(int userId, ChangeSource source, string? reason = null)
    {
        return PriceHistory.ForCost(this, 0, Currency, Cost, Currency, userId, source, reason);
    }

    /// <returns>El registro para el historial, o null si no cambió ni el costo ni la moneda.</returns>
    public PriceHistory? UpdateCost(
        decimal newCost, Currency newCurrency, int userId, ChangeSource source, string? reason = null)
    {
        DomainValidationException.Positive(newCost, "El costo");
        ValidateCurrency(newCurrency);

        if (newCost == Cost && newCurrency == Currency)
            return null;

        var history = PriceHistory.ForCost(
            this, Cost, Currency, newCost, newCurrency, userId, source, reason);

        Cost = newCost;
        Currency = newCurrency;
        return history;
    }

    public void ChangeSupplierCode(string supplierCode)
    {
        SupplierCode = DomainValidationException.RequiredText(supplierCode, "El código del proveedor");
    }

    public void MarkAsPreferred() => IsPreferred = true;

    public void RemovePreference() => IsPreferred = false;

    private static Currency ValidateCurrency(Currency currency)
    {
        if (!Enum.IsDefined(currency))
            throw new DomainValidationException("La moneda no es válida.");

        return currency;
    }
}
