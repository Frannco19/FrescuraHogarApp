using Application.Interfaces;
using Domain.Enums;

namespace Application.Strategies;

/// <summary>Suma un porcentaje al costo: 1000 con 40% da 1400.</summary>
public class PercentageMarginStrategy : IPricingStrategy
{
    public PricingStrategyType Type => PricingStrategyType.PercentageMargin;

    public decimal Calculate(decimal cost, decimal strategyValue, decimal currentPrice)
    {
        return cost * (1 + strategyValue / 100);
    }
}
