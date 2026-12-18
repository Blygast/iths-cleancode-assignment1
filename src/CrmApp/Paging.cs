namespace CrmApp;

public enum CustomerSort
{
    Name,
    Company,
    DealValueDescending,
}

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int PageIndex, int PageSize, int TotalCount)
{
    public int TotalPages => TotalCount == 0 ? 1 : (TotalCount + PageSize - 1) / PageSize;

    public bool HasPrevious => PageIndex > 0;

    public bool HasNext => PageIndex + 1 < TotalPages;

    public static PagedResult<T> Empty(int pageSize) =>
        new(Array.Empty<T>(), 0, pageSize, 0);
}

public static class Paging
{
    public static PagedResult<T> Page<T>(IReadOnlyList<T> items, int pageIndex, int pageSize)
    {
        if (pageSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(pageSize), "Sidstorleken måste vara större än noll");

        var totalPages = items.Count == 0 ? 1 : (items.Count + pageSize - 1) / pageSize;
        var page = Math.Clamp(pageIndex, 0, totalPages - 1);

        return new PagedResult<T>(
            items.Skip(page * pageSize).Take(pageSize).ToList(),
            page,
            pageSize,
            items.Count);
    }
}
