using Backend.DataTransfere.Dto;
using System.Net;

namespace Backend.Middleware;

public class GlobalExceptionHandler
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(RequestDelegate next, ILogger<GlobalExceptionHandler> logger )
    {
        _next = next;
        _logger = logger;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch ( Exception ex )
        {
            await HandleExceptionAsync(context, ex);
            _logger.LogError(ex, ex.Message);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        var statusCode = ex switch
        {
            ArgumentException => HttpStatusCode.BadRequest,
            InvalidOperationException => HttpStatusCode.BadRequest,
            KeyNotFoundException => HttpStatusCode.NotFound,
            _ => HttpStatusCode.InternalServerError,
            
        };
        var errors = new List<string>();
        var types = new List<string>();
        var innerException = ex.InnerException;

        errors.Add(ex.Message);
        types.Add(ex.GetType().Name);
        while(innerException is not null ) // This should be removed when in production. It can contain information not suitable for users
        {
            errors.Add(innerException.Message);
            types.Add(innerException.GetType().Name);
            innerException = innerException.InnerException;
        }
        
        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        var apiResponse = ApiResponse<string>.Failure(errors, types, (int)statusCode);

        await context.Response.WriteAsJsonAsync(apiResponse);
    }
}