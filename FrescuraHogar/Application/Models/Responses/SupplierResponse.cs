using Domain.Entities;

namespace Application.Models.Responses;

public class SupplierResponse
{
    public required int Id { get; init; }
    public required string BusinessName { get; init; }
    public required string Cuit { get; init; }
    public required string? Email { get; init; }
    public required string? Phone { get; init; }
    public required bool IsActive { get; init; }

    public static SupplierResponse From(Supplier supplier) => new()
    {
        Id = supplier.Id,
        BusinessName = supplier.BusinessName,
        Cuit = supplier.Cuit,
        Email = supplier.Email,
        Phone = supplier.Phone,
        IsActive = supplier.IsActive
    };
}
