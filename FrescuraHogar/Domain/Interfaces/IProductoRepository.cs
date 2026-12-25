using Domain.Entities;

namespace Domain.Interfaces;

public interface IProductoRepository : IBaseRepository<Producto>
{
    /// <summary>Página de productos activos y total de resultados.</summary>
    Task<(List<Producto> Items, int Total)> Buscar(int? categoriaId, string? texto, int pagina, int tamanioPagina);

    Task<Producto?> GetByCodigoInterno(string codigoInterno);
    Task<List<Producto>> GetConStockBajo();
}
