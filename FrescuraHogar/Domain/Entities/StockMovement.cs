using Domain.Enums;

namespace Domain.Entities;

/// <summary>Registro inmutable de un cambio de stock. Solo lo crea Product.</summary>
public class StockMovement : BaseEntity
{
    public int ProductId { get; private set; }
    public Product? Product { get; private set; }

    public int UserId { get; private set; }
    public User? User { get; private set; }

    /// <summary>Proveedor que entregó la mercadería, si se conoce.</summary>
    public int? SupplierId { get; private set; }
    public Supplier? Supplier { get; private set; }

    public MovementType Type { get; private set; }

    /// <summary>Siempre positiva: el sentido lo indica Type.</summary>
    public decimal Quantity { get; private set; }

    /// <summary>Stock que quedó después del movimiento.</summary>
    public decimal ResultingStock { get; private set; }

    public string? Reason { get; private set; }

    private StockMovement()
    {
    }

    internal StockMovement(
        Product product,
        MovementType type,
        decimal quantity,
        int userId,
        string? reason,
        int? supplierId = null)
    {
        ProductId = product.Id;
        Product = product;
        Type = type;
        Quantity = quantity;
        ResultingStock = product.CurrentStock;
        UserId = userId;
        Reason = reason?.Trim();
        SupplierId = supplierId;
    }
}
