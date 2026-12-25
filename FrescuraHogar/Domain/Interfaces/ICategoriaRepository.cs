using Domain.Entities;

namespace Domain.Interfaces;

public interface ICategoriaRepository : IBaseRepository<Categoria>
{
    Task<Categoria?> GetByNombre(string nombre);
}
