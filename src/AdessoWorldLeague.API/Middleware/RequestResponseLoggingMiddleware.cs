using System.Diagnostics;
using System.Text;

namespace AdessoWorldLeague.API.Middleware;

public class RequestResponseLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

    public RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var requestId = Guid.NewGuid().ToString();
        context.Items["RequestId"] = requestId;

        var requestBody = await ReadRequestBodyAsync(context.Request);
        
        var originalResponseBodyStream = context.Response.Body;
        using var responseBodyStream = new MemoryStream();
        context.Response.Body = responseBodyStream;

        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            LogRequest(context, requestId, requestBody);

            await _next(context);

            stopwatch.Stop();

            var responseBody = await ReadResponseBodyAsync(context.Response);

            LogResponse(context, requestId, responseBody, stopwatch.ElapsedMilliseconds);

            await responseBodyStream.CopyToAsync(originalResponseBodyStream);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            var request = context.Request;
            var endpoint = $"{request.Method} {request.Path}";
            var serviceName = GetServiceName(request.Path);
            
            _logger.LogError(ex, 
                "HTTP Exception | LogType: {LogType} | RequestId: {RequestId} | Endpoint: {Endpoint} | ServiceName: {ServiceName} | Method: {Method} | Path: {Path} | DurationMs: {DurationMs} | ErrorMessage: {ErrorMessage} | ExceptionType: {ExceptionType}",
                "EXCEPTION",
                requestId,
                endpoint,
                serviceName,
                request.Method,
                request.Path.ToString(),
                stopwatch.ElapsedMilliseconds,
                ex.Message,
                ex.GetType().Name);
            
            throw;
        }
        finally
        {
            context.Response.Body = originalResponseBodyStream;
        }
    }

    private void LogRequest(HttpContext context, string requestId, string requestBody)
    {
        var request = context.Request;
        var endpoint = $"{request.Method} {request.Path}{request.QueryString}";
        var serviceName = GetServiceName(request.Path);
        
        _logger.LogInformation(
            "HTTP Request | LogType: {LogType} | RequestId: {RequestId} | Endpoint: {Endpoint} | Method: {Method} | Path: {Path} | QueryString: {QueryString} | ServiceName: {ServiceName} | Request: {Request} | ContentType: {ContentType}",
            "REQUEST",
            requestId,
            endpoint,
            request.Method,
            request.Path.ToString(),
            request.QueryString.ToString(),
            serviceName,
            string.IsNullOrEmpty(requestBody) ? null : requestBody,
            request.ContentType);
    }

    private void LogResponse(HttpContext context, string requestId, string responseBody, long durationMs)
    {
        var response = context.Response;
        var request = context.Request;
        var endpoint = $"{request.Method} {request.Path}";
        var serviceName = GetServiceName(request.Path);
        var isSuccess = response.StatusCode >= 200 && response.StatusCode < 300;
        
        var bodyToLog = string.IsNullOrEmpty(responseBody) ? null :
            responseBody.Length > 3000 
                ? responseBody.Substring(0, 3000) + "..." 
                : responseBody;
        
        _logger.LogInformation(
            "HTTP Response | LogType: {LogType} | RequestId: {RequestId} | Endpoint: {Endpoint} | ServiceName: {ServiceName} | StatusCode: {StatusCode} | Status: {Status} | DurationMs: {DurationMs} | Response: {Response} | ContentType: {ContentType}",
            "RESPONSE",
            requestId,
            endpoint,
            serviceName,
            response.StatusCode,
            isSuccess ? "SUCCESS" : "ERROR",
            durationMs,
            bodyToLog,
            response.ContentType);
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

    private async Task<string> ReadRequestBodyAsync(HttpRequest request)
    {
        request.EnableBuffering();

        try
        {
            if (request.ContentLength == null || request.ContentLength == 0)
            {
                return string.Empty;
            }

            using var reader = new StreamReader(
                request.Body,
                Encoding.UTF8,
                detectEncodingFromByteOrderMarks: false,
                bufferSize: 1024,
                leaveOpen: true);

            var body = await reader.ReadToEndAsync();
            
            request.Body.Position = 0;

            return body;
        }
        catch
        {
            return string.Empty;
        }
    }

    private async Task<string> ReadResponseBodyAsync(HttpResponse response)
    {
        try
        {
            response.Body.Seek(0, SeekOrigin.Begin);
            
            using var reader = new StreamReader(response.Body, Encoding.UTF8, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            
            response.Body.Seek(0, SeekOrigin.Begin);
            
            return body;
        }
        catch
        {
            return string.Empty;
        }
    }
}

