using Domain.Entities;

namespace Application.Models.Responses;

public class CategoryResponse
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string? Description { get; init; }
    public required bool IsActive { get; init; }

    public static CategoryResponse From(Category category) => new()
    {
        Id = category.Id,
        Name = category.Name,
        Description = category.Description,
        IsActive = category.IsActive
    };
}
