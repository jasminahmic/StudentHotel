namespace StudentHotel.Application.Common;

/// <summary>
/// Base class for list queries with pagination and sorting.
/// </summary>
public abstract class BasePagedQuery<TItem> : IRequest<PageResult<TItem>>
{
    /// <summary>Pagination parameters (page number and page size).</summary>
    public PageRequest Paging { get; init; } = new();

    /// <summary>
    /// Column to sort by (e.g. "floor"). Each handler decides which columns are allowed;
    /// null or an unknown column falls back to the handler's default order.
    /// </summary>
    public string? SortBy { get; init; }

    /// <summary>true = descending (Z-A, 9-1), false = ascending.</summary>
    public bool SortDescending { get; init; }
}
