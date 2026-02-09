using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace PolicyManagementApi.Filters
{
    public class GlobalResponseFilter : IAsyncResultFilter
    {
        public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
        {
            var result = context.Result as ObjectResult;
            if (result != null)
            {
                var wrappedResponse = new
                {
                    success = true,
                    data = result.Value,
                    message = result.StatusCode == 200 ? "Request successful" : "Request completed with status code " + result.StatusCode,
                    trace_id = context.HttpContext.TraceIdentifier,
                    status_code = result.StatusCode
                };
                context.Result = new ObjectResult(wrappedResponse)
                {
                    StatusCode = result.StatusCode
                };
            }

            await next();
        }
    }
    
}
