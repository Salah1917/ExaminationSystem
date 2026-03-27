namespace ExamSystem.Application.Common.Responses;

public class PagedResponse<T> : ApiResponse<T>
{
    public Pagination? Pagination { get; set; }
}
