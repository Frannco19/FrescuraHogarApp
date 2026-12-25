using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class ProductoRepository : BaseRepository<Producto>, IProductoRepository
{
    public ProductoRepository(FrescuraHogarDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<(List<Producto> Items, int Total)> Buscar(
        int? categoriaId, string? texto, int pagina, int tamanioPagina)
    {
        var consulta = _dbContext.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Where(p => p.Activo);

        if (categoriaId.HasValue)
            consulta = consulta.Where(p => p.CategoriaId == categoriaId);

        if (!string.IsNullOrWhiteSpace(texto))
        {
            var buscado = texto.Trim();
            var patron = $"%{EscaparLike(buscado)}%";

            // ILike busca sin distinguir mayúsculas de minúsculas.
            consulta = consulta.Where(p =>
                EF.Functions.ILike(p.Nombre, patron, "\\") ||
                EF.Functions.ILike(p.CodigoInterno, patron, "\\") ||
                p.CodigoBarras == buscado);
        }

        var total = await consulta.CountAsync();
        var items = await consulta
            .OrderBy(p => p.Nombre)
            .ThenBy(p => p.Id)
            .Skip((pagina - 1) * tamanioPagina)
            .Take(tamanioPagina)
            .ToListAsync();

        return (items, total);
    }

    public async Task<Producto?> GetByCodigoInterno(string codigoInterno)
    {
        return await _dbContext.Productos.FirstOrDefaultAsync(p => p.CodigoInterno == codigoInterno.Trim());
    }

    public async Task<List<Producto>> GetConStockBajo()
    {
        return await _dbContext.Productos
            .AsNoTracking()
            .Where(p => p.Activo && p.StockActual <= p.StockMinimo)
            .OrderBy(p => p.Nombre)
            .ToListAsync();
    }

    // % y _ son comodines en LIKE: se escapan para buscarlos como texto común.
    private static string EscaparLike(string texto)
    {
        return texto.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
    }
}
