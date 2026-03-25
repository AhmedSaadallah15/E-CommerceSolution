using E_Commerce.Services.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Web.CustomMiddleWares
{
    public class ExeptionHandlerMiddleWare
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExeptionHandlerMiddleWare> _logger;

        public ExeptionHandlerMiddleWare(RequestDelegate next , ILogger<ExeptionHandlerMiddleWare> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next.Invoke(httpContext);
                await HandleNotFoundEndpointAsync(httpContext);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error While Processing The Http Requset");

                var problem = new ProblemDetails()
                {
                    Title = "Internal Server Error",
                    Detail = ex.Message ,
                    Status = ex switch
                    {
                        NotFoundException => StatusCodes.Status404NotFound,

                        _ => StatusCodes.Status500InternalServerError
                    }
                };
                httpContext.Response.StatusCode = problem.Status.Value;
                await httpContext.Response.WriteAsJsonAsync(problem);
            }
        }

        private static async Task HandleNotFoundEndpointAsync(HttpContext httpContext)
        {
            if (httpContext.Response.StatusCode == StatusCodes.Status404NotFound && httpContext.Response.HasStarted)
            {
                var response = new ProblemDetails()
                {
                    Title = "Error While Processing The Http Requset - Endpoint Is Not Found",
                    Detail = $"Endpoint {httpContext.Request.Path} Not Found",
                    Status = StatusCodes.Status404NotFound,
                    Instance = httpContext.Request.Path
                };
                await httpContext.Response.WriteAsJsonAsync(response);
            }
        }
    }
}
