namespace ExamSystem.Application.Common.Responses;

public static class ResponseFactory
{
    public static ApiResponse<T> Success<T>(T data, string code = "SUCCESS", string? message = null)
    {
        return new ApiResponse<T>
        {
            Success = true,
            Code = code,
            Message = message,
            Data = data
        };
    }

    public static ApiResponse<T> Failure<T>(string code, string? message = null, List<string>? errors = null)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Code = code,
            Message = message,
            Errors = errors
        };
    }
}
