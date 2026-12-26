using Domain.Entities;

namespace Domain.Interfaces;

public interface ICategoryRepository : IBaseRepository<Category>
{
    /// <summary>Busca por nombre sin distinguir mayúsculas de minúsculas.</summary>
    Task<Category?> GetByName(string name);

    Task<bool> HasActiveProducts(int categoryId);
}
