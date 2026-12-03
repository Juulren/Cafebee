using Cafebee.Api.Localization;
using Cafebee.Api.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Cafebee.Api.Middleware;

/// <summary>
/// Turns exceptions into RFC 7807 Problem Details responses, so controllers stay free of try/catch.
/// </summary>
public class GlobalExceptionHandler(IProblemDetailsService problemDetails, ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
    {
        var (status, title) = exception switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, Messages.Get("Not found")),
            BusinessRuleException => (StatusCodes.Status400BadRequest, Messages.Get("Request not allowed")),
            ConflictException => (StatusCodes.Status409Conflict, Messages.Get("Conflict")),
            _ => (StatusCodes.Status500InternalServerError, Messages.Get("Something went wrong"))
        };

        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Unhandled error on {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);

        httpContext.Response.StatusCode = status;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                // Never leak internal error details to the client.
                Detail = status == StatusCodes.Status500InternalServerError
                    ? Messages.Get("An unexpected error occurred. Please try again.")
                    : exception.Message
            }
        });
    }
}
