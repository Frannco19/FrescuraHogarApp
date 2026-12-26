using Domain.Entities;

namespace Domain.Interfaces;

public interface ISupplierRepository : IBaseRepository<Supplier>
{
    Task<Supplier?> GetByCuit(string cuit);
}
