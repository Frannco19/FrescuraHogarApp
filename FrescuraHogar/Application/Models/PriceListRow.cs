namespace Application.Models;

/// <summary>Una fila de la lista del proveedor, todavía sin validar.</summary>
/// <param name="RowNumber">Número de fila en el archivo, para que la persona la encuentre.</param>
/// <param name="InternalCode">Opcional: código propio del producto, para vincularlo la primera vez.</param>
/// <param name="Cost">Null si está vacío o no es un número.</param>
/// <param name="CostText">El costo tal como figura en el archivo, para informar el error.</param>
/// <param name="Currency">Opcional: vacío significa pesos.</param>
public record PriceListRow(
    int RowNumber, string SupplierCode, string InternalCode, decimal? Cost, string CostText, string Currency);
