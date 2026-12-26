using Application.Interfaces;
using Domain.Enums;

namespace Application.Strategies;

/// <summary>El precio lo decide una persona: un cambio de costo no lo modifica.</summary>
public class ManualPriceStrategy : IPricingStrategy
{
    public PricingStrategyType Type => PricingStrategyType.Manual;

    public decimal Calculate(decimal cost, decimal strategyValue, decimal currentPrice)
    {
        return currentPrice;
    }
}
