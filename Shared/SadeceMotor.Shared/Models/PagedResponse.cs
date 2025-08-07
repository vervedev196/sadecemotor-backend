namespace SadeceMotor.Shared.Models;

public class PagedResponse<TResponse> : Response<List<TResponse>>
{
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
    public bool HasPreviousPage => PageIndex > 1;
    public bool HasNextPage => TotalPages != 1 && PageIndex < TotalPages;

    public PagedResponse(List<TResponse> data, int count, int pageIndex, int pageSize)
    {
        var pageCount = count <= 1 ? 1 : (int)Math.Ceiling(count / (double)pageSize);
        var page15Count = pageCount >= 60 ? 60 : pageCount;
        var page45Count = pageCount >= 20 ? 20 : pageCount;
        TotalPages = pageSize == 15 ? page15Count : page45Count;
        PageIndex = pageIndex;
        PageSize = pageSize;
        TotalCount = count;
        Data = data;
        Success = true;
        Errors = null;
    }
}

public class PagedResponse<TResponse, TFilter> : PagedResponse<TResponse>
{
    public object Filter { get; set; }
    
    public PagedResponse(List<TResponse> data, TFilter filter, int count, int pageIndex, int pageSize) : base(data, count, pageIndex, pageSize)
    {
        Filter = filter;
    }
}