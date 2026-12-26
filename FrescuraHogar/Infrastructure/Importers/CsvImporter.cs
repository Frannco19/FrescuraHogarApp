using System.Globalization;
using System.Text;
using Application.Interfaces;
using Application.Models;
using CsvHelper;
using CsvHelper.Configuration;

namespace Infrastructure.Importers;

/// <summary>Lee un .csv separado por punto y coma, tabulación o coma.</summary>
public class CsvImporter : IFileImporter
{
    // Excel en español separa con punto y coma, porque la coma es el decimal.
    private static readonly string[] Delimiters = [";", "\t", ","];

    public bool CanRead(string fileName) => fileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase);

    public List<PriceListRow> Read(Stream file)
    {
        var text = ReadText(file);

        // El separador correcto es el que permite encontrar los títulos.
        foreach (var delimiter in Delimiters)
        {
            if (PriceListTable.TryConvert(Split(text, delimiter)) is { } rows)
                return rows;
        }

        throw PriceListTable.MissingColumns();
    }

    private static List<RawRow> Split(string text, string delimiter)
    {
        var configuration = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            Delimiter = delimiter,
            BadDataFound = null
        };
        using var parser = new CsvParser(new StringReader(text), configuration);
        var rows = new List<RawRow>();

        while (parser.Read())
            rows.Add(new RawRow(parser.RawRow, parser.Record!.ToList<object>()));

        return rows;
    }

    /// <summary>Excel guarda los CSV en UTF-8 o en la codificación de Windows, según la opción elegida.</summary>
    private static string ReadText(Stream file)
    {
        using var memory = new MemoryStream();
        file.CopyTo(memory);
        var bytes = memory.ToArray();

        try
        {
            return new UTF8Encoding(false, throwOnInvalidBytes: true).GetString(bytes).TrimStart('\uFEFF');
        }
        catch (DecoderFallbackException)
        {
            return Encoding.Latin1.GetString(bytes);
        }
    }
}
