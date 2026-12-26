using Application.Models.Requests;
using Application.Models.Responses;

namespace Application.Interfaces;

public interface IProductService
{
    Task<PagedResponse<ProductResponse>> Search(ProductSearchRequest request);
    Task<ProductResponse> Get(int id);
    Task<ProductResponse> Create(ProductRequest request);
    Task<ProductResponse> Update(int id, ProductRequest request);
    Task Activate(int id);
    Task Deactivate(int id);
}
