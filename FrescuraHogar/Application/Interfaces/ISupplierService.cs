using Application.Models.Requests;
using Application.Models.Responses;

namespace Application.Interfaces;

public interface ISupplierService
{
    Task<List<SupplierResponse>> GetAll(bool includeInactive);
    Task<SupplierResponse> Get(int id);
    Task<SupplierResponse> Create(SupplierRequest request);
    Task<SupplierResponse> Update(int id, SupplierRequest request);
    Task Activate(int id);
    Task Deactivate(int id);
}
