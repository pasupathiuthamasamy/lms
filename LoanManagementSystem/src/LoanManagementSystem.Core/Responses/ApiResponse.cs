namespace LoanManagementSystem.Core.Responses;

public class ApiResponse<T>
{
    public bool Success { get; init; }
    public T? Data { get; init; }
    public ApiError? Error { get; init; }

    public ApiResponse() { }

    public static ApiResponse<T> SuccessResponse(T data)
    {
        return new ApiResponse<T>
        {
            Success = true,
            Data = data,
            Error = null,
        };
    }

    public static ApiResponse<T> FailureResponse(ApiError error)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Error = error,
            Data = default,
        };
    }
}
