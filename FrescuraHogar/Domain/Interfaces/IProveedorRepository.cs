using Domain.Entities;

namespace Domain.Interfaces;

public interface IProveedorRepository : IBaseRepository<Proveedor>
{
    Task<Proveedor?> GetByCuit(string cuit);
}
