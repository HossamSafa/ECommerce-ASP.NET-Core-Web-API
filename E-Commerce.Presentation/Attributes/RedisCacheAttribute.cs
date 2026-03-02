using E_Commerce.ServicesAbstraction;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Presentation.Attributes
{
    internal class RedisCacheAttribute : ActionFilterAttribute
    {
        private readonly int _durationInMin;

        public RedisCacheAttribute(int DurationInMin = 5)
        {
            _durationInMin = DurationInMin;
        }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Get Cache Service From DI Container
            var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();

            // Create Cache Key Based On Request Path and Query string
            var cacheKey = CreateCacheKey(context.HttpContext.Request);

            // Check If Cached Data Exisits
            var cachedValue = await cacheService.GetAsync(cacheKey);
            // If Exisits, Return Cached Data And Skip Executing Of EndPoint
            if(cachedValue is not null)
            {
                context.Result = new ContentResult()
                {
                    Content = cachedValue,
                    ContentType = "application/Json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }

            // If Not Exisits, Execute The EndPoint And Store the Result in Cache If 200 Ok Response

            var ExecutedContext = await next.Invoke();
            if(ExecutedContext.Result is OkObjectResult result)
            {
                await cacheService.SetAsync(cacheKey, result.Value!, TimeSpan.FromMinutes(_durationInMin));
            }

            
        }

        // /api/products
        // /api/products?brandId=2&typeId=1
        // /api/products?typeId=1
        // /api/products?typeId=1&brandId=2

        private string CreateCacheKey(HttpRequest request)
        {
            StringBuilder Key = new StringBuilder();
            Key.Append(request.Path); // api/Products|
            foreach (var item in request.Query.OrderBy(X => X.Key))
                Key.Append($"|{item.Key}-{item.Value}"); // api/Products/brandId-2|typeId-1
            return Key.ToString();

        }

    }
}
