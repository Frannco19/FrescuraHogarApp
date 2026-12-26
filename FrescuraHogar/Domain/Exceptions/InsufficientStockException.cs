namespace Domain.Exceptions;

/// <summary>Se intentó sacar más stock del disponible.</summary>
public class InsufficientStockException : DomainException
{
    public decimal AvailableStock { get; }
    public decimal RequestedQuantity { get; }

    public InsufficientStockException(string product, decimal availableStock, decimal requestedQuantity)
        : base($"Stock insuficiente de {product}: hay {availableStock} y se pidieron {requestedQuantity}.")
    {
        AvailableStock = availableStock;
        RequestedQuantity = requestedQuantity;
    }
}
