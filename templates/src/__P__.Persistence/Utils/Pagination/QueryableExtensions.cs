using __P__.Application.Utilities.Pagination;

namespace __P__.Persistence.Utils.Pagination;

public static class QueryableExtensions
{
    public static IQueryable<T> Paginate<T>(this IQueryable<T> queryable, PaginationFilter filter)
    {
        var page = Math.Max(filter.Page, 1);
        var pageSize = Math.Clamp(filter.PageSize, 1, 100);
        return queryable.Skip((page - 1) * pageSize).Take(pageSize);
    }
}
