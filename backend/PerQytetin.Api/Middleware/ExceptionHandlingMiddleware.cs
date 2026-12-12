using System.Text.Json;
using PerQytetin.Api.Exceptions;

namespace PerQytetin.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger
    )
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
        catch (Exception e)
        {
            if (context.Response.HasStarted)
                throw;

            if (e is InvalidStatusTransitionException or ReportValidationException or ReportNotFoundException)
                _logger.LogWarning("Request failed: {Message}", e.Message);
            else
                _logger.LogError(e, "Unhandled exception");

            await HandleExceptionAsync(context, e);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        var (statusCode, message) = ex switch
        {
            InvalidStatusTransitionException => (StatusCodes.Status409Conflict, ex.Message),
            ReportValidationException => (StatusCodes.Status400BadRequest, ex.Message),
            ReportNotFoundException => (StatusCodes.Status404NotFound, ex.Message),
            NotFoundException => (StatusCodes.Status404NotFound, ex.Message),
            UnauthorizedException => (StatusCodes.Status403Forbidden, ex.Message),
            BusinessRuleException => (StatusCodes.Status400BadRequest, ex.Message),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred."),
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var payload = JsonSerializer.Serialize(new { error = message });
        return context.Response.WriteAsync(payload);
    }
}
