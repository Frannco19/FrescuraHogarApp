using Application.Interfaces;
using Domain.Enums;

namespace Application.Strategies;

/// <summary>Suma un monto fijo al costo: 1000 más 300 da 1300.</summary>
public class FixedAmountStrategy : IPricingStrategy
{
    public PricingStrategyType Type => PricingStrategyType.FixedAmount;

    public decimal Calculate(decimal cost, decimal strategyValue, decimal currentPrice)
    {
        return cost + strategyValue;
    }
}
