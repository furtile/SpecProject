using Microsoft.AspNetCore.Mvc;

namespace SpecProject.Presentation.Errors;

public sealed record ApiError(string Message);

public static class ApiErrorResponses
{
    public static IActionResult NotFound(string message)
    {
        return new NotFoundObjectResult(new ApiError(message));
    }

    public static IActionResult BadRequest(IEnumerable<string> errors)
    {
        var errorMessage = string.Join(" ", errors);
        return new BadRequestObjectResult(new ApiError(errorMessage));
    }
}
