using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MiniSupermarket.API.Filters
{
    // Action Filter đo thời gian thực thi của mọi API Endpoint (Cross-Cutting Concern)
    public class ExecutionTimeFilter : IActionFilter
    {
        private const string TimerKey = "ExecutionTimer";

        public void OnActionExecuting(ActionExecutingContext context)
        {
            context.HttpContext.Items[TimerKey] = Stopwatch.StartNew();
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            if (context.HttpContext.Items[TimerKey] is Stopwatch sw)
            {
                sw.Stop();
                var elapsedMs = sw.ElapsedMilliseconds;
                var action = context.ActionDescriptor.DisplayName;
                var user = context.HttpContext.User?.Identity?.Name ?? "Anonymous";

                context.HttpContext.Response.Headers["X-Execution-Time-Ms"] = elapsedMs.ToString();
                Console.WriteLine($"[PERF] User={user} | {action} hoàn tất trong {elapsedMs} ms");
            }
        }
    }
}
