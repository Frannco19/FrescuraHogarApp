namespace Domain.Enums;

/// <summary>Sentido de un movimiento de stock. La cantidad siempre es positiva.</summary>
public enum MovementType
{
    Entry = 1,
    Exit = 2,
    PositiveAdjustment = 3,
    NegativeAdjustment = 4
}
