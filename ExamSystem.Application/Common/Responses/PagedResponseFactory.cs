namespace ExamSystem.Application.Common.Responses;

public static class PagedResponseFactory
{
    public static PagedResponse<T> Create<T>(
        T data,
        string code,
        int pageNumber,
        int pageSize,
        int totalCount)
    {
        return new PagedResponse<T>
        {
            Success = true,
            Code = code,
            Data = data,
            Pagination = new Pagination
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            }
        };
    }
}
