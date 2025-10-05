using System.Text.Json;
using ByWay.APIs.ErrorHandling;

namespace ByWay.APIs.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;
        private readonly IWebHostEnvironment _environment;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IWebHostEnvironment environment)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next.Invoke(httpContext);
            }
            catch (Exception ex)
            {
                // log exception 
                _logger.LogError(ex, ex.Message);

                // make the response manualy
                httpContext.Response.ContentType = "application/json";
                httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

                // Exception Response object
                var response = _environment.IsDevelopment() ?
                            new ApiExceptionResponse(StatusCodes.Status500InternalServerError, ex.Message, ex.StackTrace)
                            : new ApiExceptionResponse(StatusCodes.Status500InternalServerError);

                var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

                var jsonResponse = JsonSerializer.Serialize(response, options);

                await httpContext.Response.WriteAsync(jsonResponse);
            }


        }
    }
}
