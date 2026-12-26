namespace Domain.Enums;

/// <summary>Forma de calcular el precio de venta de un producto.</summary>
public enum PricingStrategyType
{
    Manual = 1,
    PercentageMargin = 2,
    FixedAmount = 3
}
