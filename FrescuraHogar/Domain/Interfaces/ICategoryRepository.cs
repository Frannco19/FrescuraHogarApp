using Domain.Entities;

namespace Domain.Interfaces;

public interface ICategoryRepository : IBaseRepository<Category>
{
    Task<Category?> GetByName(string name);
}
