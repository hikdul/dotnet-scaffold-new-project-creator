namespace __P__.Application.Utilities.Pagination;

/// <summary>One page of <typeparamref name="T"/> plus the total number of records.</summary>
public class PagedResult<T>
{
    public List<T> Items { get; set; } = [];
    public int TotalCount { get; set; }
}
