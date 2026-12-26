using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MiniSupermarket.API.Filters
{
    // Exception Filter tập trung: không để lộ StackTrace ra ngoài Client khi có lỗi 500
    public class GlobalExceptionFilter : IExceptionFilter
    {
        private readonly ILogger<GlobalExceptionFilter> _logger;

        public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger)
        {
            _logger = logger;
        }

        public void OnException(ExceptionContext context)
        {
            _logger.LogError(context.Exception, "Lỗi không mong muốn tại {Path}", context.HttpContext.Request.Path);

            context.Result = new ObjectResult(new
            {
                success = false,
                statusCode = StatusCodes.Status500InternalServerError,
                message = "Đã xảy ra lỗi hệ thống nội bộ. Vui lòng thử lại sau!"
            })
            {
                StatusCode = StatusCodes.Status500InternalServerError
            };

            context.ExceptionHandled = true;
        }
    }
}
