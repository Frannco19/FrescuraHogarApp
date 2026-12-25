namespace Domain.Exceptions;

/// <summary>Se intentó sacar más stock del disponible.</summary>
public class StockInsuficienteException : DomainException
{
    public decimal StockDisponible { get; }
    public decimal CantidadSolicitada { get; }

    public StockInsuficienteException(string producto, decimal stockDisponible, decimal cantidadSolicitada)
        : base($"Stock insuficiente de {producto}: hay {stockDisponible} y se pidieron {cantidadSolicitada}.")
    {
        StockDisponible = stockDisponible;
        CantidadSolicitada = cantidadSolicitada;
    }
}
