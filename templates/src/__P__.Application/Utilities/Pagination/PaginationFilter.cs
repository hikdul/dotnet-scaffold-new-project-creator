namespace __P__.Application.Utilities.Pagination;

/// <summary>Page request: <see cref="Page"/> starts at 1.</summary>
public class PaginationFilter
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
