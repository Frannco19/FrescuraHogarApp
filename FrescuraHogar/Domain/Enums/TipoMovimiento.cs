namespace Domain.Enums;

/// <summary>Sentido de un movimiento de stock. La cantidad siempre es positiva.</summary>
public enum TipoMovimiento
{
    Entrada = 1,
    Salida = 2,
    AjustePositivo = 3,
    AjusteNegativo = 4
}
