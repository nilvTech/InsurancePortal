
using InsureFlow.Api.Middleware;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace InsureFlow.Api.ExceptionHandling;

public sealed class InsureFlowExceptionHandler(
    ILogger<InsureFlowExceptionHandler> logger,
    IHostEnvironment environment)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is OperationCanceledException &&
            httpContext.RequestAborted.IsCancellationRequested)
        {
            httpContext.Response.StatusCode =
                StatusCodes.Status499ClientClosedRequest;

            return true;
        }

        if (httpContext.Response.HasStarted)
        {
            return false;
        }

        var traceId = httpContext.TraceIdentifier;

        var correlationId =
            httpContext.Items[
                CorrelationIdMiddleware.HeaderName]?.ToString();

        var (statusCode, title) = exception switch
        {
            KeyNotFoundException =>
                (StatusCodes.Status404NotFound,
                    "The requested resource was not found."),

            ArgumentException =>
                (StatusCodes.Status400BadRequest,
                    "The request contains invalid input."),

            InvalidOperationException =>
                (StatusCodes.Status409Conflict,
                    "The requested operation conflicts with the current resource state."),

            _ =>
                (StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred.")
        };

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(
                exception,
                "Unhandled exception while processing {Method} {Path}. TraceId: {TraceId}, CorrelationId: {CorrelationId}",
                httpContext.Request.Method,
                httpContext.Request.Path,
                traceId,
                correlationId);
        }
        else
        {
            logger.LogWarning(
                "Request rejected with status {StatusCode} while processing {Method} {Path}. Reason: {Reason}. TraceId: {TraceId}, CorrelationId: {CorrelationId}",
                statusCode,
                httpContext.Request.Method,
                httpContext.Request.Path,
                exception.Message,
                traceId,
                correlationId);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Instance = httpContext.Request.Path
        };

        problemDetails.Extensions["traceId"] = traceId;

        if (!string.IsNullOrWhiteSpace(correlationId))
        {
            problemDetails.Extensions["correlationId"] =
                correlationId;
        }

        // Expected client errors can safely expose their business message.
        if (statusCode < StatusCodes.Status500InternalServerError)
        {
            problemDetails.Detail = exception.Message;
        }
        // Show complete exception details only in Development.
        else if (environment.IsDevelopment())
        {
            problemDetails.Detail = exception.ToString();
        }

        httpContext.Response.StatusCode = statusCode;

        httpContext.Response.ContentType =
            "application/problem+json";

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            cancellationToken);

        return true;
    }
}
