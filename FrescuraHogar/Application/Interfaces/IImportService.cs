using Application.Models.Responses;

namespace Application.Interfaces;

public interface IImportService
{
    /// <summary>
    /// Lee la lista de un proveedor. Sin confirm solo muestra qué cambiaría. Con confirm
    /// aplica todas las filas juntas, o ninguna si alguna tiene un error.
    /// </summary>
    Task<ImportResponse> ImportPrices(
        int supplierId, string fileName, Stream file, bool confirm, int userId);
}
