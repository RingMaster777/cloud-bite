using CloudBite.Exceptions;
using System.Net;
using System.Text.Json;

namespace CloudBite.Middleware;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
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
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var statusCode = exception switch
        {
            BadRequestException => HttpStatusCode.BadRequest,
            UnauthorizedException => HttpStatusCode.Unauthorized,
            NotFoundException => HttpStatusCode.NotFound,
            _ => HttpStatusCode.InternalServerError
        };

        var path = context.Request.Path;
        var method = context.Request.Method;
        var correlationId = context.TraceIdentifier;

        // Log detailed error information
        _logger.LogError(exception, 
            "API Error: {Method} {Path} | Status: {StatusCode} | CorrelationId: {CorrelationId} | Message: {Message}",
            method, path, statusCode, correlationId, exception.Message);

        // Log inner exceptions if they exist
        if (exception.InnerException != null)
        {
            _logger.LogError(exception.InnerException,
                "InnerException for {Path}: {InnerMessage}",
                path, exception.InnerException.Message);
        }

        var response = new
        {
            error = exception.Message,
            statusCode = (int)statusCode,
            timestamp = DateTime.UtcNow,
            path = path.Value,
            traceId = correlationId,
            details = exception.InnerException?.Message
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var jsonResponse = JsonSerializer.Serialize(response);
        await context.Response.WriteAsync(jsonResponse);
    }
}
