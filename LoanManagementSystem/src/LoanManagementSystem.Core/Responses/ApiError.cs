namespace LoanManagementSystem.Core.Responses;

public class ApiError
{
    public string Code { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;

    public ApiError() { }

    public ApiError(string message)
    {
        Code = string.Empty;
        Message = message;
    }

    public ApiError(string code, string message)
    {
        Code = code;
        Message = message;
    }
}
