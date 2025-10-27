using System.Net;
using System.Text.Json;
using AdessoWorldLeague.Domain.Exceptions;
using FluentValidation;

namespace AdessoWorldLeague.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
        var request = context.Request;
        var requestId = context.Items["RequestId"]?.ToString() ?? Guid.NewGuid().ToString();
        var endpoint = $"{request.Method} {request.Path}";
        var serviceName = GetServiceName(request.Path);
        
        var response = context.Response;
        response.ContentType = "application/json";

        var errorResponse = new ErrorResponse();
        string errorType;

        switch (exception)
        {
            case ValidationException validationException:
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                errorResponse.Message = "Validasyon hatası";
                errorResponse.Errors = validationException.Errors
                    .Select(e => e.ErrorMessage)
                    .ToList();
                errorType = "ValidationError";
                break;
            
            case DomainException domainException:
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                errorResponse.Message = domainException.Message;
                errorType = "DomainError";
                break;

            default:
                response.StatusCode = (int)HttpStatusCode.InternalServerError;
                errorResponse.Message = "Bir hata oluştu. Lütfen daha sonra tekrar deneyiniz.";
                errorType = "InternalServerError";
                break;
        }

        _logger.LogError(exception,
            "Exception Handled | LogType: {LogType} | RequestId: {RequestId} | Endpoint: {Endpoint} | ServiceName: {ServiceName} | ErrorType: {ErrorType} | StatusCode: {StatusCode} | ErrorMessage: {ErrorMessage} | ExceptionType: {ExceptionType} | ValidationErrors: {ValidationErrors}",
            "EXCEPTION",
            requestId,
            endpoint,
            serviceName,
            errorType,
            response.StatusCode,
            errorResponse.Message,
            exception.GetType().Name,
            errorResponse.Errors.Any() ? string.Join("; ", errorResponse.Errors) : null);

        var result = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await response.WriteAsync(result);
    }
    
    private string GetServiceName(PathString path)
    {
        var segments = path.ToString().Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (segments.Length >= 2 && segments[0].Equals("api", StringComparison.OrdinalIgnoreCase))
        {
            return $"{segments[1]}Service";
        }
        return "UnknownService";
    }
}

public class ErrorResponse
{
    public string Message { get; set; } = string.Empty;
    public List<string> Errors { get; set; } = new();
}

