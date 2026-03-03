using ErrorOr;
using LaonManagementSystem.Api.Mappers;
using LoanManagementSystem.Core.Responses;
using LoanManagementSystem.Core.Results;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagementSystem.Api.Extensions;

public static class ErrorOrResponseExtensions
{
    public static IActionResult ToActionResult<T>(this ErrorOr<T> result)
    {
        if (!result.IsError)
        {
            var value = result.Value;

            var successResponse = ApiResponse<T>.SuccessResponse(value);
            return new OkObjectResult(successResponse);
        }

        var error = result.FirstError;
        var apiError = new ApiError(error.Code, error.Description);

        var errorResponse = ApiResponse<T>.FailureResponse(apiError);

        return new ObjectResult(errorResponse)
        {
            StatusCode = MapStatusCodeFromErrorOrType.Map(error.Type),
        };
    }
}
