using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ProductManagement.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (ValidationException ex)
        {
            _logger.LogWarning(
                "Validation failed for {Method} {Path}. ErrorCount: {ErrorCount}",
                context.Request.Method,
                context.Request.Path,
                ex.Errors.Count());

            var errors = ex.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group
                        .Select(error => error.ErrorMessage)
                        .ToArray());

            var problemDetails = new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                Title = "One or more validation errors occurred.",
                Status = StatusCodes.Status400BadRequest,
                Instance = context.Request.Path
            };

            problemDetails.Extensions["errors"] = errors;

            await WriteProblemDetailsAsync(
                context,
                problemDetails);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(
                ex,
                "Resource not found for {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            var problemDetails = new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.5",
                Title = "The requested resource was not found.",
                Status = StatusCodes.Status404NotFound,
                Instance = context.Request.Path
            };

            await WriteProblemDetailsAsync(
                context,
                problemDetails);
        }


        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(
                "Unauthorized access attempt for {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            var problemDetails = new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.2",
                Title = "Unauthorized access.",
                Detail = ex.Message,
                Status = StatusCodes.Status401Unauthorized,
                Instance = context.Request.Path
            };

            await WriteProblemDetailsAsync(
                context,
                problemDetails);
        }


        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(
                ex,
                "Operation conflict for {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            var problemDetails = new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.10",
                Title = "A registration conflict occurred.",
                Detail = ex.Message,
                Status = StatusCodes.Status409Conflict,
                Instance = context.Request.Path
            };

            await WriteProblemDetailsAsync(
                context,
                problemDetails);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "An unexpected error occurred for {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            var problemDetails = new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc9110#section-15.6.1",
                Title = "An unexpected server error occurred.",
                Status = StatusCodes.Status500InternalServerError,
                Instance = context.Request.Path
            };

            await WriteProblemDetailsAsync(
                context,
                problemDetails);
        }
    }

    private async Task WriteProblemDetailsAsync(
        HttpContext context,
        ProblemDetails problemDetails)
    {
        if (context.Response.HasStarted)
        {
            _logger.LogWarning(
                "Cannot write ProblemDetails because the response has already started.");

            throw new InvalidOperationException(
                "The response has already started.");
        }

        context.Response.Clear();

        problemDetails.Extensions["traceId"] =
            context.TraceIdentifier;

        context.Response.StatusCode =
            problemDetails.Status ??
            StatusCodes.Status500InternalServerError;

        await context.Response.WriteAsJsonAsync(
            problemDetails,
            options: null,
            contentType: "application/problem+json",
            cancellationToken: context.RequestAborted);
    }
}
