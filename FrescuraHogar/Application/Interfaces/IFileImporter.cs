using Application.Models;

namespace Application.Interfaces;

/// <summary>
/// Lee la lista de precios de un proveedor. ImportService trabaja con las filas
/// sin saber de qué formato vinieron.
/// </summary>
public interface IFileImporter
{
    bool CanRead(string fileName);

    /// <exception cref="Domain.Exceptions.DomainValidationException">
    /// El archivo está dañado o le faltan las columnas obligatorias.
    /// </exception>
    List<PriceListRow> Read(Stream file);
}
