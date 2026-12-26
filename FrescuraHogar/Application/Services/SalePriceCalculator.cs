using Application.Interfaces;
using Application.Models.Responses;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;

namespace Application.Services;

/// <summary>Calcula el precio de venta. Lo comparten la carga manual y la importación.</summary>
public class SalePriceCalculator
{
    private const decimal MaxSalePrice = 999_999_999;

    private readonly Dictionary<PricingStrategyType, IPricingStrategy> _strategies;

    public SalePriceCalculator(IEnumerable<IPricingStrategy> strategies)
    {
        _strategies = strategies.ToDictionary(strategy => strategy.Type);
    }

    /// <summary>
    /// Con costo en pesos o precio manual no hace falta la cotización, así que se puede
    /// trabajar aunque el servicio del dólar esté caído.
    /// </summary>
    public static bool NeedsExchangeRate(Product product, Currency costCurrency) =>
        costCurrency == Currency.USD && product.PricingStrategy != PricingStrategyType.Manual;

    /// <summary>Polimorfismo: cada estrategia sabe calcular su precio, sin ningún if por tipo.</summary>
    /// <param name="exchangeRate">Null si no hace falta convertir: ver NeedsExchangeRate.</param>
    public decimal Calculate(Product product, decimal cost, ExchangeRateResponse? exchangeRate)
    {
        var strategy = _strategies[product.PricingStrategy];
        var costInPesos = cost * (exchangeRate?.Rate ?? 1);
        var price = RoundMoney(strategy.Calculate(costInPesos, product.StrategyValue, product.SalePrice));

        return price <= MaxSalePrice
            ? price
            : throw new DomainValidationException(
                $"El precio calculado para {product.Name} es demasiado alto. Revisá el costo, la moneda y la estrategia.");
    }

    public static decimal RoundMoney(decimal amount) => Math.Round(amount, 2, MidpointRounding.AwayFromZero);
}
