using System.Diagnostics;
using System.Text;
using AgricultureApi.Utilities;

namespace AgricultureApi.Middleware;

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
        var stopwatch = Stopwatch.StartNew();

        await LogRequest(context.Request);

        var originalBodyStream = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();

            await LogResponse(context.Response, stopwatch.ElapsedMilliseconds);

            await responseBody.CopyToAsync(originalBodyStream);
        }
    }

    private async Task LogRequest(HttpRequest request)
    {
        try
        {
            request.EnableBuffering();

            var requestBody = string.Empty;
            if (request.ContentLength > 0)
            {
                using var reader = new StreamReader(
                    request.Body,
                    encoding: Encoding.UTF8,
                    detectEncodingFromByteOrderMarks: false,
                    leaveOpen: true);

                requestBody = await reader.ReadToEndAsync();
                request.Body.Position = 0;
            }

            var requestLog = new
            {
                Timestamp = DateTime.UtcNow,
                Method = request.Method,
                Path = request.Path.ToString(),
                QueryString = request.QueryString.ToString(),
                Headers = request.Headers
                    .Where(h => !IsSensitiveHeader(h.Key))
                    .ToDictionary(h => h.Key, h => h.Value.ToString()),
                Body = requestBody,
                ClientIp = request.HttpContext.Connection.RemoteIpAddress?.ToString()
            };

            _logger.LogInformation("HTTP Request: {Request}",
                JsonSerializer.SerializeForLogging(requestLog, "password", "token", "authorization"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error logging request");
        }
    }

    private async Task LogResponse(HttpResponse response, long elapsedMilliseconds)
    {
        try
        {
            response.Body.Seek(0, SeekOrigin.Begin);
            var responseBody = await new StreamReader(response.Body).ReadToEndAsync();
            response.Body.Seek(0, SeekOrigin.Begin);

            var responseLog = new
            {
                Timestamp = DateTime.UtcNow,
                StatusCode = response.StatusCode,
                Headers = response.Headers
                    .Where(h => !IsSensitiveHeader(h.Key))
                    .ToDictionary(h => h.Key, h => h.Value.ToString()),
                Body = TruncateBody(responseBody, 5000),
                ElapsedMilliseconds = elapsedMilliseconds
            };

            if (response.StatusCode >= 400)
            {
                _logger.LogWarning("HTTP Response (Error): {Response}",
                    JsonSerializer.Serialize(responseLog));
            }
            else
            {
                _logger.LogInformation("HTTP Response: {Response}",
                    JsonSerializer.Serialize(responseLog));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error logging response");
        }
    }

    private static bool IsSensitiveHeader(string headerName)
    {
        var sensitiveHeaders = new[]
        {
            "authorization",
            "cookie",
            "set-cookie",
            "x-api-key",
            "x-auth-token"
        };

        return sensitiveHeaders.Contains(headerName.ToLowerInvariant());
    }

    private static string TruncateBody(string body, int maxLength)
    {
        if (string.IsNullOrEmpty(body) || body.Length <= maxLength)
            return body;

        return body[..maxLength] + "... (truncated)";
    }
}

public static class RequestResponseLoggingMiddlewareExtensions
{
    public static IApplicationBuilder UseRequestResponseLogging(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<RequestResponseLoggingMiddleware>();
    }
}
