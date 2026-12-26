using System.Text;
using Application.Models;
using ClosedXML.Excel;
using Domain.Exceptions;
using Infrastructure.Importers;
using Microsoft.Extensions.Logging.Abstractions;

namespace Infrastructure.Tests.Importers;

public class ImporterTests
{
    private readonly ExcelImporter _excel = new(NullLogger<ExcelImporter>.Instance);
    private readonly CsvImporter _csv = new();

    [Fact]
    public void Excel_FindsTitlesBelowTheHeadingAndKeepsRowNumbers()
    {
        var rows = _excel.Read(CreateExcel(sheet =>
        {
            sheet.Cell("A1").Value = "Lista de precios de diciembre";
            sheet.Cell("A3").Value = "Código";
            sheet.Cell("B3").Value = "Descripción";
            sheet.Cell("C3").Value = "Precio";
            sheet.Cell("D3").Value = "Moneda";
            sheet.Cell("A4").Value = "A-1";
            sheet.Cell("C4").Value = 1234.567;
            sheet.Cell("D4").Value = "USD";

            // Fila 5 vacía. Código numérico con ceros adelante y costo con fórmula.
            sheet.Cell("A6").Value = 123;
            sheet.Cell("A6").Style.NumberFormat.Format = "00000";
            sheet.Cell("C6").FormulaA1 = "100*1.5";
            sheet.Cell("A7").Value = 456;
            sheet.Cell("C7").Value = "consultar";
        }));

        Assert.Equal(
        [
            new PriceListRow(4, "A-1", "", 1234.567m, "1234.567", "USD"),
            new PriceListRow(6, "00123", "", 150m, "150", ""),
            new PriceListRow(7, "456", "", null, "consultar", "")
        ], rows);
    }

    [Theory]
    [InlineData("Código;Costo\nA-1;1234,56", "utf-8")]
    [InlineData("Código;Costo\nA-1;1234,56", "latin1")]
    [InlineData("codigo_proveedor,costo\nA-1,\"1.234,56\"", "utf-8")]
    [InlineData("SKU\tDescripción\tPrecio de lista\nA-1\tx\t$ 1.234,56", "utf-8")]
    public void Csv_AcceptsUsualSeparatorsAndEncodings(string text, string encoding)
    {
        var row = Assert.Single(_csv.Read(new MemoryStream(Encoding.GetEncoding(encoding).GetBytes(text))));

        Assert.Equal((2, "A-1", 1234.56m), (row.RowNumber, row.SupplierCode, row.Cost));
    }

    [Theory]
    [InlineData("1500", 1500.0)]
    [InlineData("1.500", 1500.0)]
    [InlineData("1.234.567,8", 1234567.8)]
    [InlineData("1,234.5", 1234.5)]
    [InlineData("1,234,567", 1234567.0)]
    [InlineData("1,5", 1.5)]
    [InlineData("12.5", 12.5)]
    [InlineData("$ 99,90", 99.9)]
    [InlineData("doce", null)]
    [InlineData("U$S 5", null)]
    public void Cost_IsReadInArgentineAndEnglishFormat(string text, double? expected)
    {
        var row = Assert.Single(_csv.Read(new MemoryStream(Encoding.UTF8.GetBytes($"Codigo;Costo\nA-1;{text}"))));

        Assert.Equal((decimal?)expected, row.Cost);
    }

    [Fact]
    public void DamagedFileOrMissingColumns_Throws()
    {
        var text = new MemoryStream(Encoding.UTF8.GetBytes("Nombre;Stock\nLavandina;5"));

        Assert.Throws<DomainValidationException>(() => _csv.Read(text));
        Assert.Throws<DomainValidationException>(() => _excel.Read(new MemoryStream([1, 2, 3])));
        Assert.Throws<DomainValidationException>(() => _excel.Read(CreateExcel(_ => { })));
    }

    private static MemoryStream CreateExcel(Action<IXLWorksheet> fill)
    {
        using var workbook = new XLWorkbook();
        fill(workbook.AddWorksheet("Lista"));
        var file = new MemoryStream();
        workbook.SaveAs(file, new SaveOptions { EvaluateFormulasBeforeSaving = true });
        file.Position = 0;
        return file;
    }
}
