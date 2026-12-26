using Application.Interfaces;
using Application.Models;
using ClosedXML.Excel;
using Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Importers;

/// <summary>Lee la primera hoja visible de un archivo .xlsx.</summary>
public class ExcelImporter : IFileImporter
{
    private readonly ILogger<ExcelImporter> _logger;

    public ExcelImporter(ILogger<ExcelImporter> logger)
    {
        _logger = logger;
    }

    public bool CanRead(string fileName) => fileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase);

    public List<PriceListRow> Read(Stream file)
    {
        List<RawRow> rows;

        try
        {
            using var workbook = new XLWorkbook(file);
            var sheet = workbook.Worksheets.First(s => s.Visibility == XLWorksheetVisibility.Visible);
            var lastColumn = sheet.LastColumnUsed()?.ColumnNumber() ?? 0;

            rows = sheet.RowsUsed()
                .Select(row => new RawRow(row.RowNumber(), row.Cells(1, lastColumn).Select(ReadCell).ToList()))
                .ToList();
        }
        // Un archivo dañado o con contraseña puede fallar de muchas formas distintas.
        catch (Exception exception)
        {
            _logger.LogWarning("No se pudo leer el Excel: {Error}", exception.Message);
            throw new DomainValidationException(
                "No se pudo leer el archivo. Revisá que sea un Excel .xlsx sin contraseña.");
        }

        return PriceListTable.TryConvert(rows) ?? throw PriceListTable.MissingColumns();
    }

    private static object ReadCell(IXLCell cell)
    {
        // En una fórmula se usa el resultado que guardó Excel.
        var value = cell.HasFormula ? cell.CachedValue : cell.Value;

        if (value.IsNumber)
        {
            // Un código 00123 se guarda como 123 con formato 00000: se recuperan los ceros.
            var format = cell.Style.NumberFormat.Format;
            return format.Length > 1 && format.All(c => c == '0')
                ? cell.GetFormattedString()
                : (decimal)value.GetNumber();
        }

        // Un #N/A o #REF! llega como texto, y el análisis lo informa como error de la fila.
        return value.ToString();
    }
}
