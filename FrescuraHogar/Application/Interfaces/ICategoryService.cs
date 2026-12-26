using Application.Models.Requests;
using Application.Models.Responses;

namespace Application.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryResponse>> GetAll(bool includeInactive);
    Task<CategoryResponse> Get(int id);
    Task<CategoryResponse> Create(CategoryRequest request);
    Task<CategoryResponse> Update(int id, CategoryRequest request);
    Task Activate(int id);
    Task Deactivate(int id);
}
