using System.Linq.Expressions;

namespace StudentHotel.Application.Common;

/// <summary>
/// Sort by column for paged lists. The column name comes from the client, so it is only
/// looked up in a whitelist (the handler's dictionary) and never used as SQL or a property name.
/// </summary>
public static class QueryableSortingExtensions
{
    public static IOrderedQueryable<T> SortByColumn<T>(
        this IQueryable<T> query,
        string? sortBy,
        bool descending,
        IReadOnlyDictionary<string, Expression<Func<T, object>>> columns,
        string defaultColumn)
    {
        // Unknown or empty column -> default column, ascending
        if (string.IsNullOrWhiteSpace(sortBy) || !columns.TryGetValue(sortBy, out var column))
        {
            column = columns[defaultColumn];
            descending = false;
        }

        return descending ? query.OrderByDescending(column) : query.OrderBy(column);
    }
}
