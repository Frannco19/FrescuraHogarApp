using Domain.Enums;

namespace Application.Interfaces;

/// <summary>
/// Una forma de calcular el precio de venta. Para agregar otra alcanza con una clase nueva:
/// SalePriceCalculator no cambia.
/// </summary>
public interface IPricingStrategy
{
    PricingStrategyType Type { get; }

    /// <param name="cost">Costo del proveedor preferido, en pesos.</param>
    /// <param name="strategyValue">Porcentaje o monto que se suma al costo.</param>
    /// <param name="currentPrice">Precio de venta actual.</param>
    decimal Calculate(decimal cost, decimal strategyValue, decimal currentPrice);
}
