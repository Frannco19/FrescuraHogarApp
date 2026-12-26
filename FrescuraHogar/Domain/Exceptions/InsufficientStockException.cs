using System.Globalization;

namespace Domain.Exceptions;

/// <summary>Se intentó sacar más stock del disponible.</summary>
public class InsufficientStockException : DomainException
{
    private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("es-AR");

    public decimal AvailableStock { get; }
    public decimal RequestedQuantity { get; }

    public InsufficientStockException(string product, decimal availableStock, decimal requestedQuantity)
        : base($"Stock insuficiente de {product}: " +
            $"hay {Format(availableStock)} y se pidieron {Format(requestedQuantity)}.")
    {
        AvailableStock = availableStock;
        RequestedQuantity = requestedQuantity;
    }

    // Sin ceros de más: 10,000 kilos se podría leer como diez mil.
    private static string Format(decimal quantity) => quantity.ToString("0.###", Culture);
}
