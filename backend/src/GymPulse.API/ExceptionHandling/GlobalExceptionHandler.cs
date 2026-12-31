
using GymPulse.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace GymPulse.API.ExceptionHandling;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (statusCode, title) = exception switch
        {
            MemberNotFoundException =>
                (StatusCodes.Status404NotFound, "Not Found"),

            DuplicateMemberException =>
                (StatusCodes.Status409Conflict, "Conflict"),

            ValidationException =>
                (StatusCodes.Status400BadRequest, "Validation Failed"),

            ArgumentException =>
                (StatusCodes.Status400BadRequest, "Bad Request"),

            _ =>
                (StatusCodes.Status500InternalServerError,
                "Internal Server Error")
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(
                exception,
                "Unhandled exception. TraceId: {TraceId}",
                Activity.Current?.Id ?? httpContext.TraceIdentifier);
        }
        else
        {
            _logger.LogWarning(
                "Request failed with status {StatusCode}. " +
                "Exception: {ExceptionType}. TraceId: {TraceId}",
                statusCode,
                exception.GetType().Name,
                Activity.Current?.Id ?? httpContext.TraceIdentifier);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = statusCode ==
                StatusCodes.Status500InternalServerError
                    ? "An unexpected error occurred."
                    : exception.Message,
            Instance = httpContext.Request.Path.Value
        };

        problemDetails.Extensions["traceId"] =
       Activity.Current?.Id ?? httpContext.TraceIdentifier;

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            options: null,
            contentType: "application/problem+json",
            cancellationToken: cancellationToken);

        return true;
    }
}
