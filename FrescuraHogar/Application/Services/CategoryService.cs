using Application.Interfaces;
using Application.Models.Requests;
using Application.Models.Responses;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CategoryService(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
    {
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<CategoryResponse>> GetAll(bool includeInactive)
    {
        var categories = await _categoryRepository.GetAll();

        return categories
            .Where(category => category.IsActive || includeInactive)
            .OrderBy(category => category.Name)
            .Select(CategoryResponse.From)
            .ToList();
    }

    public async Task<CategoryResponse> Get(int id)
    {
        return CategoryResponse.From(await Find(id));
    }

    public async Task<CategoryResponse> Create(CategoryRequest request)
    {
        await EnsureNameIsAvailable(request.Name);

        var category = new Category(request.Name, request.Description);
        _categoryRepository.Add(category);
        await _unitOfWork.SaveChangesAsync();

        return CategoryResponse.From(category);
    }

    public async Task<CategoryResponse> Update(int id, CategoryRequest request)
    {
        var category = await Find(id);
        await EnsureNameIsAvailable(request.Name, id);

        category.UpdateDetails(request.Name, request.Description);
        await _unitOfWork.SaveChangesAsync();

        return CategoryResponse.From(category);
    }

    public async Task Activate(int id)
    {
        (await Find(id)).Activate();
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task Deactivate(int id)
    {
        var category = await Find(id);

        if (await _categoryRepository.HasActiveProducts(id))
            throw new DomainValidationException(
                "La categoría tiene productos activos. Pasalos a otra categoría o desactivalos primero.");

        category.Deactivate();
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Category> Find(int id)
    {
        return await _categoryRepository.Get(id) ?? throw new EntityNotFoundException("la categoría", id);
    }

    /// <param name="ownId">Id de la categoría que se modifica: puede conservar su propio nombre.</param>
    private async Task EnsureNameIsAvailable(string name, int? ownId = null)
    {
        var existing = await _categoryRepository.GetByName(name);

        if (existing is not null && existing.Id != ownId)
            throw new DuplicateEntityException($"Ya existe la categoría {existing.Name}.");
    }
}
