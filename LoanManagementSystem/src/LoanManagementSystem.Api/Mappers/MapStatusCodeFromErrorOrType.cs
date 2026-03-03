using ErrorOr;

namespace LaonManagementSystem.Api.Mappers;

public static class MapStatusCodeFromErrorOrType
{
    public static int Map(ErrorType type)
    {
        return type switch
        {
            ErrorType.Failure => StatusCodes.Status422UnprocessableEntity,
            ErrorType.Unexpected => StatusCodes.Status500InternalServerError,
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            _ => StatusCodes.Status500InternalServerError
        };
    }
}