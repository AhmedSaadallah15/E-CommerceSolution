using E_Commerce.Services_Abstraction;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System.Text;

namespace E_Commerce.Presentation.Attributes;

internal class RedisCacheAttribute :ActionFilterAttribute
{
    private readonly int _durationInMinutes;

    public RedisCacheAttribute(int durationInMinutes = 5)
    {
        _durationInMinutes = durationInMinutes;
    }

    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var chaheService = context.HttpContext.RequestServices.GetRequiredService<ICacheServices>();
        //Create Cache Key 
        var chacheKey = CreateCacheKey(context.HttpContext.Request);
        //If Exists 
        var cacheValue = await chaheService.GetAsync(chacheKey);
        if (cacheValue is not null)
        {
            context.Result = new ContentResult()
            {
                Content = cacheValue,
                ContentType = "application/Json",
                StatusCode = StatusCodes.Status200OK
            };
            return;
        }
       var excutedContext = await next.Invoke();
        if(excutedContext.Result is OkObjectResult result)
        {
           await chaheService.SetAsync(chacheKey , result.Value! , TimeSpan.FromMinutes(_durationInMinutes));
        }

    }


    private string CreateCacheKey(HttpRequest request)
    {
        StringBuilder key = new StringBuilder();
        key.Append(request.Path);
        foreach (var item in request.Query.OrderBy(x=>x.Key))
        {
            key.Append($"|{item.Key}-{item.Value}");
        }
        return key.ToString();  
    }

}
