using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Web.Factories;

public static class ApiResponseFactory
{
    public static IActionResult ApiValidationResponse(ActionContext actionContext)
    {
        var errors = actionContext.ModelState.Where(e => e.Value.Errors.Count > 0)
                  .ToDictionary(x => x.Key, x => x.Value.Errors.Select(x => x.ErrorMessage).ToArray());
        var problem = new ProblemDetails()
        {
            Title = "Validation Errors",
            Detail = "One Or More Validation Error Occurred",
            Status = StatusCodes.Status400BadRequest,
            Extensions = { { "Errors", errors } }

        };
        return new BadRequestObjectResult(problem);
    }




}
