namespace eCommerce.API.Middlewares;

public class ExceptionHandlingMiddleware
{
    public readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (Exception ex)
        {
            // Log the exception type and message
            _logger.LogError($"{ex.GetType().ToString()}: {ex.Message}");
            
            if (ex.InnerException is not null)
            {
                // Log the inner exception type and message
                _logger.LogError($"{ex.InnerException.ToString()}: {ex.InnerException.Message}");
            }

            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

            // Internal server error
            var newMessage = new
            {
                Message = ex.Message,
                Type = ex.GetType().ToString()
            };

            await httpContext.Response.WriteAsJsonAsync(newMessage);
        }
    }
}

public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandlingMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}