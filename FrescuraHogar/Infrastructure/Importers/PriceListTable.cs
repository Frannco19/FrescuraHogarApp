using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Application.Models;
using Domain.Exceptions;

namespace Infrastructure.Importers;

/// <summary>Una fila del archivo. Cada celda es un texto o, si Excel la guardó como número, un decimal.</summary>
public record RawRow(int Number, List<object> Cells);

/// <summary>
/// Encuentra las columnas por su título y convierte las filas. Es igual para Excel y CSV.
/// </summary>
public static partial class PriceListTable
{
    // Muchas listas traen el nombre del proveedor y la fecha arriba de los títulos.
    private const int HeaderSearchRows = 20;

    private static readonly string[] SupplierCodeTitles =
        ["codigo", "cod", "codigoproveedor", "codproveedor", "codigoarticulo", "codarticulo", "sku", "suppliercode"];
    private static readonly string[] InternalCodeTitles = ["codigointerno", "codinterno", "internalcode"];
    private static readonly string[] CostTitles =
        ["costo", "precio", "preciocosto", "preciodecosto", "preciounitario", "preciolista", "preciodelista", "cost", "price"];
    private static readonly string[] CurrencyTitles = ["moneda", "currency"];

    /// <returns>Null si no están los títulos obligatorios: código y costo.</returns>
    public static List<PriceListRow>? TryConvert(List<RawRow> rows)
    {
        for (var i = 0; i < Math.Min(rows.Count, HeaderSearchRows); i++)
        {
            var titles = rows[i].Cells.ConvertAll(cell => Normalize(cell.ToString()!));
            var supplierCode = FindColumn(titles, SupplierCodeTitles);
            var cost = FindColumn(titles, CostTitles);

            if (supplierCode < 0 || cost < 0)
                continue;

            var internalCode = FindColumn(titles, InternalCodeTitles);
            var currency = FindColumn(titles, CurrencyTitles);

            return rows.Skip(i + 1)
                .Where(row => row.Cells.Exists(cell => Text(cell) != ""))
                .Select(row => new PriceListRow(
                    row.Number,
                    TextAt(row, supplierCode),
                    TextAt(row, internalCode),
                    ParseNumber(CellAt(row, cost)),
                    TextAt(row, cost),
                    TextAt(row, currency)))
                .ToList();
        }

        return null;
    }

    public static DomainValidationException MissingColumns() => new(
        "No se encontraron las columnas Código y Costo. Revisá que la primera hoja tenga esos títulos.");

    /// <summary>
    /// Acepta 1234,56 y 1.234,56 (Argentina), y también 1234.56 y 1,234.56.
    /// Un punto seguido de tres cifras, como 1.500, se toma como mil quinientos.
    /// </summary>
    private static decimal? ParseNumber(object cell)
    {
        if (cell is decimal number)
            return number;

        var text = Text(cell).Replace("$", "").Replace(" ", "").Replace("\u00A0", "");
        var lastComma = text.LastIndexOf(',');
        var lastDot = text.LastIndexOf('.');

        // El último separador es el decimal, salvo que esté separando miles.
        if (ThousandsWithDots().IsMatch(text))
            text = text.Replace(".", "");
        else if (ThousandsWithCommas().IsMatch(text))
            text = text.Replace(",", "");
        else if (lastComma > lastDot)
            text = text.Replace(".", "").Replace(',', '.');
        else
            text = text.Replace(",", "");

        return decimal.TryParse(
            text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture, out var value)
            ? value
            : null;
    }

    [GeneratedRegex(@"^\d{1,3}(\.\d{3})+$")]
    private static partial Regex ThousandsWithDots();

    // Con una sola coma, 1,500 es uno y medio: en Argentina la coma es decimal.
    [GeneratedRegex(@"^\d{1,3}(,\d{3}){2,}$")]
    private static partial Regex ThousandsWithCommas();

    private static int FindColumn(List<string> titles, string[] accepted) =>
        titles.FindIndex(title => accepted.Contains(title));

    private static object CellAt(RawRow row, int column) =>
        column >= 0 && column < row.Cells.Count ? row.Cells[column] : "";

    private static string TextAt(RawRow row, int column) => Text(CellAt(row, column));

    private static string Text(object cell) => Convert.ToString(cell, CultureInfo.InvariantCulture)!.Trim();

    /// <summary>"Código Proveedor" y "codigo_proveedor" quedan iguales: codigoproveedor.</summary>
    private static string Normalize(string title) => new(title
        .Normalize(NormalizationForm.FormD)
        .Where(char.IsAsciiLetterOrDigit)
        .Select(char.ToLowerInvariant)
        .ToArray());
}
