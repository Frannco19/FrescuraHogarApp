using Application.Interfaces;
using Application.Models.Requests;
using Application.Models.Responses;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Application.Services;

public class SupplierService : ISupplierService
{
    private readonly ISupplierRepository _supplierRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SupplierService(ISupplierRepository supplierRepository, IUnitOfWork unitOfWork)
    {
        _supplierRepository = supplierRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<SupplierResponse>> GetAll(bool includeInactive)
    {
        var suppliers = await _supplierRepository.GetAll();

        return suppliers
            .Where(supplier => supplier.IsActive || includeInactive)
            .OrderBy(supplier => supplier.BusinessName)
            .Select(SupplierResponse.From)
            .ToList();
    }

    public async Task<SupplierResponse> Get(int id)
    {
        return SupplierResponse.From(await Find(id));
    }

    public async Task<SupplierResponse> Create(SupplierRequest request)
    {
        await EnsureCuitIsAvailable(request.Cuit);

        var supplier = new Supplier(request.BusinessName, request.Cuit, request.Email, request.Phone);
        _supplierRepository.Add(supplier);
        await _unitOfWork.SaveChangesAsync();

        return SupplierResponse.From(supplier);
    }

    public async Task<SupplierResponse> Update(int id, SupplierRequest request)
    {
        var supplier = await Find(id);
        await EnsureCuitIsAvailable(request.Cuit, id);

        supplier.UpdateDetails(request.BusinessName, request.Cuit, request.Email, request.Phone);
        await _unitOfWork.SaveChangesAsync();

        return SupplierResponse.From(supplier);
    }

    public async Task Activate(int id)
    {
        (await Find(id)).Activate();
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task Deactivate(int id)
    {
        (await Find(id)).Deactivate();
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Supplier> Find(int id)
    {
        return await _supplierRepository.Get(id) ?? throw new EntityNotFoundException("el proveedor", id);
    }

    /// <param name="ownId">Id del proveedor que se modifica: puede conservar su propio CUIT.</param>
    private async Task EnsureCuitIsAvailable(string cuit, int? ownId = null)
    {
        var existing = await _supplierRepository.GetByCuit(cuit);

        if (existing is not null && existing.Id != ownId)
            throw new DuplicateEntityException($"El CUIT {existing.Cuit} ya pertenece a {existing.BusinessName}.");
    }
}
