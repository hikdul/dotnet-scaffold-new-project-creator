namespace __P__.API.Utilities.Pagination;

public static class HttpContextExtensions
{
    /// <summary>Adds the total number of records as the "total-records" response header.</summary>
    public static void InsertPaginationHeader(this HttpContext httpContext, int totalRecords)
    {
        httpContext.Response.Headers.Append("total-records", totalRecords.ToString());
    }
}
