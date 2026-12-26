namespace Application.Models.Responses;

/// <summary>Una página de resultados, con el total para armar la paginación.</summary>
public class PagedResponse<T>
{
    public required List<T> Items { get; init; }
    public required int Total { get; init; }
    public required int Page { get; init; }
    public required int PageSize { get; init; }
    public int TotalPages => (int)Math.Ceiling(Total / (double)PageSize);
}
