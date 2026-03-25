using E_Commerce.Shared.CommonResult;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace E_Commerce.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ApiBaseController : ControllerBase
{

    protected IActionResult HandleResult(Result result)
    {
        if (result.IsSuccess)
            return NoContent();
        else 
            return HandleProblem(result.Errors);
    }

    protected ActionResult<TValue> HandleReslut<TValue>(Result<TValue> result)
    {
        if (result.IsSuccess)
            return Ok(result.Value);
        else
            return HandleProblem(result.Errors);
    }

    private ActionResult HandleProblem(IReadOnlyList<Error> errors)
    {
        if (errors.Count == 0)
            return Problem
                (
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Unxepected Error"
                );

        if (errors.All(x => x.Type == ErrorType.Validation))
            return HandleValidationErrors(errors);

        return HandleSingleError(errors[0]);
    }

    private ActionResult HandleSingleError(Error error)
    {
        return Problem
            (
                title: error.Code,
                detail: error.Description,
                type: error.Type.ToString(),
                statusCode: MapErrorTypeToStatus(error.Type)

            );
    }

    private static int MapErrorTypeToStatus(ErrorType errorType) => errorType switch
    {
        ErrorType.NotFound => StatusCodes.Status404NotFound,
        ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
        ErrorType.Forbidden => StatusCodes.Status403Forbidden,
        ErrorType.Validation => StatusCodes.Status400BadRequest,
        ErrorType.InvalidCrendentials => StatusCodes.Status401Unauthorized,
        ErrorType.Failure => StatusCodes.Status500InternalServerError,
        _ => StatusCodes.Status500InternalServerError
    };

    private  ActionResult HandleValidationErrors(IReadOnlyList<Error> errors)
    {
        var modelState = new ModelStateDictionary();
        foreach (var error in errors)
        {
            modelState.AddModelError(error.Code , error.Description );
        }
        return ValidationProblem(modelState);
    }
}
