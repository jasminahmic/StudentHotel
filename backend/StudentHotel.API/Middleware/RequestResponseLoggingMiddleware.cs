using System.Diagnostics;
using System.Text;

namespace StudentHotel.API.Middleware;

/// <summary>
/// Middleware that logs incoming HTTP requests and outgoing responses,
/// including duration, method, path, and status code.
/// Bodies are not logged for /api/auth (login, refresh, logout, activate, change-password),
/// because they contain passwords and tokens.
/// </summary>
public sealed class RequestResponseLoggingMiddleware(
    RequestDelegate next,
    ILogger<RequestResponseLoggingMiddleware> logger)
{
    private const int SlowRequestThresholdMs = 400; // 400 ms

    // Requests under this path carry passwords or tokens: log only method, path, status and duration
    private static readonly PathString SensitivePath = new("/api/auth");

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var request = context.Request;
        var hideBodies = request.Path.StartsWithSegments(SensitivePath, StringComparison.OrdinalIgnoreCase);

        // Read request body (only for POST/PUT, never for sensitive paths)
        string? requestBody = null;
        if (!hideBodies && request.Method is "POST" or "PUT")
        {
            request.EnableBuffering();
            using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
            requestBody = await reader.ReadToEndAsync();
            request.Body.Position = 0;
        }

        // Capture original response stream
        var originalBodyStream = context.Response.Body;
        await using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        try
        {
            await next(context);
        }
        finally
        {
            stopwatch.Stop();

            // read response text for logging
            responseBody.Seek(0, SeekOrigin.Begin);
            var responseText = await new StreamReader(responseBody).ReadToEndAsync();
            responseBody.Seek(0, SeekOrigin.Begin);

            var logMessage = new StringBuilder()
                .AppendLine("HTTP Request/Response Log:")
                .AppendLine($"  Path: {request.Path}")
                .AppendLine($"  Method: {request.Method}")
                .AppendLine($"  Status: {context.Response.StatusCode}")
                .AppendLine($"  Duration: {stopwatch.ElapsedMilliseconds} ms");

            if (!string.IsNullOrWhiteSpace(requestBody))
                logMessage.AppendLine($"  Request Body: {requestBody}");

            if (hideBodies)
                logMessage.AppendLine("  Bodies: hidden (sensitive path)");
            else if (!string.IsNullOrWhiteSpace(responseText))
                logMessage.AppendLine($"  Response Body: {responseText}");

            var elapsed = stopwatch.ElapsedMilliseconds;
            if (elapsed > SlowRequestThresholdMs)
            {
                logger.LogWarning("[SLOW REQUEST] {Path} took {Elapsed} ms", request.Path, elapsed);

                // Bugfix 27.10.2025: safe write to disk (does not break the response if the folder does not exist)
                try
                {
                    var logDir = Path.Combine(AppContext.BaseDirectory, "Logs");
                    Directory.CreateDirectory(logDir);
                    var logPath = Path.Combine(logDir, "slow-requests.log");
                    await File.AppendAllTextAsync(logPath, $"{DateTime.UtcNow:u} | {request.Path} | {elapsed} ms{Environment.NewLine}");
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Failed writing slow-request log.");
                }
            }

            logger.LogInformation("{Log}", logMessage.ToString());

            // Bugfix 27.10.2025: IMPORTANT: put the original stream back and copy the body into it, so the JSON error message reaches the client
            context.Response.Body = originalBodyStream;
            await responseBody.CopyToAsync(originalBodyStream);
        }
    }
}