using Domain.Enums;

namespace Application.Models.Responses;

/// <summary>Resultado de leer una lista de precios, fila por fila.</summary>
public class ImportResponse
{
    /// <summary>False en la vista previa, o si hubo errores: en ese caso no cambió nada.</summary>
    public required bool Applied { get; init; }

    public required string SupplierName { get; init; }

    /// <summary>Cotización usada para calcular los precios. Vacía si no hizo falta.</summary>
    public required ExchangeRateResponse? ExchangeRate { get; init; }

    public int TotalRows => Rows.Count;
    public int Updated => Count(ImportRowStatus.Updated);
    public int New => Count(ImportRowStatus.New);
    public int Unchanged => Count(ImportRowStatus.Unchanged);
    public int Skipped => Count(ImportRowStatus.Skipped);
    public int Errors => Count(ImportRowStatus.Error);

    public required List<ImportRowResponse> Rows { get; init; }

    private int Count(ImportRowStatus status) => Rows.Count(row => row.Status == status);
}

public enum ImportRowStatus
{
    /// <summary>Cambia el costo de un producto que ya tenía este proveedor.</summary>
    Updated = 1,

    /// <summary>Agrega este proveedor a un producto existente.</summary>
    New = 2,

    /// <summary>El costo es el mismo.</summary>
    Unchanged = 3,

    /// <summary>No se aplica, pero no impide importar el resto.</summary>
    Skipped = 4,

    /// <summary>Hay que corregir la fila: con un solo error no se importa nada.</summary>
    Error = 5
}

public class ImportRowResponse
{
    public required int RowNumber { get; init; }
    public required string SupplierCode { get; init; }
    public required ImportRowStatus Status { get; init; }

    /// <summary>Por qué la fila tiene un error o se salteó.</summary>
    public string? Message { get; init; }

    public string? ProductName { get; init; }
    public decimal? PreviousCost { get; init; }
    public Currency? PreviousCurrency { get; init; }
    public decimal? NewCost { get; init; }
    public Currency? Currency { get; init; }

    /// <summary>Un porcentaje muy alto suele ser un error de tipeo en la lista.</summary>
    public decimal? CostChangePercent { get; init; }

    public decimal? PreviousSalePrice { get; init; }
    public decimal? NewSalePrice { get; init; }
}
