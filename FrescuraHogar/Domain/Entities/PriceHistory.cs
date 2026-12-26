using Domain.Enums;

namespace Domain.Entities;

/// <summary>Registro inmutable de un cambio de precio. Solo lo crean Product y ProductSupplier.</summary>
public class PriceHistory : BaseEntity
{
    public int ProductId { get; private set; }
    public Product? Product { get; private set; }

    /// <summary>Vacío cuando cambió el precio de venta.</summary>
    public int? ProductSupplierId { get; private set; }
    public ProductSupplier? ProductSupplier { get; private set; }

    public int UserId { get; private set; }
    public User? User { get; private set; }

    public PriceType PriceType { get; private set; }
    public decimal PreviousPrice { get; private set; }
    public Currency PreviousCurrency { get; private set; }
    public decimal NewPrice { get; private set; }
    public Currency Currency { get; private set; }

    /// <summary>Cotización del dólar aplicada, si hubo conversión.</summary>
    public decimal? ExchangeRateUsed { get; private set; }

    public ChangeSource Source { get; private set; }
    public string? Reason { get; private set; }

    private PriceHistory()
    {
    }

    internal static PriceHistory ForCost(
        ProductSupplier productSupplier,
        decimal previousPrice,
        Currency previousCurrency,
        decimal newPrice,
        Currency newCurrency,
        int userId,
        ChangeSource source,
        string? reason)
    {
        return new PriceHistory
        {
            ProductId = productSupplier.ProductId,
            Product = productSupplier.Product,
            ProductSupplierId = productSupplier.Id,
            ProductSupplier = productSupplier,
            PriceType = PriceType.Cost,
            PreviousPrice = previousPrice,
            PreviousCurrency = previousCurrency,
            NewPrice = newPrice,
            Currency = newCurrency,
            UserId = userId,
            Source = source,
            Reason = reason?.Trim()
        };
    }

    internal static PriceHistory ForSale(
        Product product,
        decimal previousPrice,
        decimal newPrice,
        int userId,
        ChangeSource source,
        string? reason,
        decimal? exchangeRateUsed)
    {
        return new PriceHistory
        {
            ProductId = product.Id,
            Product = product,
            PriceType = PriceType.Sale,
            PreviousPrice = previousPrice,
            PreviousCurrency = Currency.ARS,
            NewPrice = newPrice,
            Currency = Currency.ARS,
            ExchangeRateUsed = exchangeRateUsed,
            UserId = userId,
            Source = source,
            Reason = reason?.Trim()
        };
    }
}
