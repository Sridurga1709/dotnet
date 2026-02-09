using Microsoft.AspNetCore.Mvc.Filters;

namespace PolicyManagementApi.Filters
{
    public class PerformanceActionFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            var resultContext = await next();
            stopwatch.Stop();

            // You can log the execution time here or add it to the response headers
            var executionTime = stopwatch.ElapsedMilliseconds;
            // log
            Console.WriteLine($"Action executed in {executionTime} ms");
        }
    }
}