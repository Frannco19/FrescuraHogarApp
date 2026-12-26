using Application.Interfaces;
using Application.Models.Requests;
using Application.Models.Responses;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(
        IProductRepository productRepository, ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResponse<ProductResponse>> Search(ProductSearchRequest request)
    {
        var (items, total) = await _productRepository.Search(
            request.CategoryId, request.Search, request.IncludeInactive, request.Page, request.PageSize);

        return new PagedResponse<ProductResponse>
        {
            Items = items.Select(product => ProductResponse.From(product, product.Category!.Name)).ToList(),
            Total = total,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }

    public async Task<ProductResponse> Get(int id)
    {
        var product = await _productRepository.GetWithCategory(id) ?? throw NotFound(id);
        return ProductResponse.From(product, product.Category!.Name);
    }

    public async Task<ProductResponse> Create(ProductRequest request)
    {
        var category = await FindActiveCategory(request.CategoryId);
        await EnsureCodesAreAvailable(request);

        var product = new Product(
            request.InternalCode,
            request.Name,
            category.Id,
            request.UnitOfMeasure,
            request.MinimumStock,
            request.Barcode);

        _productRepository.Add(product);
        await _unitOfWork.SaveChangesAsync();

        return ProductResponse.From(product, category.Name);
    }

    public async Task<ProductResponse> Update(int id, ProductRequest request)
    {
        var product = await _productRepository.GetWithCategory(id) ?? throw NotFound(id);

        // Si la categoría no cambia, se acepta aunque hoy esté desactivada.
        var category = request.CategoryId == product.CategoryId
            ? product.Category!
            : await FindActiveCategory(request.CategoryId);
        await EnsureCodesAreAvailable(request, id);

        product.UpdateDetails(
            request.InternalCode,
            request.Name,
            category.Id,
            request.UnitOfMeasure,
            request.MinimumStock,
            request.Barcode);
        await _unitOfWork.SaveChangesAsync();

        return ProductResponse.From(product, category.Name);
    }

    public async Task Activate(int id)
    {
        var product = await _productRepository.Get(id) ?? throw NotFound(id);
        await FindActiveCategory(product.CategoryId);

        product.Activate();
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task Deactivate(int id)
    {
        var product = await _productRepository.Get(id) ?? throw NotFound(id);

        product.Deactivate();
        await _unitOfWork.SaveChangesAsync();
    }

    private static EntityNotFoundException NotFound(int id) => new("el producto", id);

    private async Task<Category> FindActiveCategory(int categoryId)
    {
        var category = await _categoryRepository.Get(categoryId);

        return category is { IsActive: true }
            ? category
            : throw new DomainValidationException("La categoría no existe o está desactivada.");
    }

    /// <param name="ownId">Id del producto que se modifica: puede conservar sus propios códigos.</param>
    private async Task EnsureCodesAreAvailable(ProductRequest request, int? ownId = null)
    {
        var sameCode = await _productRepository.GetByInternalCode(request.InternalCode);
        if (sameCode is not null && sameCode.Id != ownId)
            throw new DuplicateEntityException(
                $"El código interno {sameCode.InternalCode} ya pertenece a {sameCode.Name}.");

        if (string.IsNullOrWhiteSpace(request.Barcode))
            return;

        var sameBarcode = await _productRepository.GetByBarcode(request.Barcode);
        if (sameBarcode is not null && sameBarcode.Id != ownId)
            throw new DuplicateEntityException(
                $"El código de barras {sameBarcode.Barcode} ya pertenece a {sameBarcode.Name}.");
    }
}
