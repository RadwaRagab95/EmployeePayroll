using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Payroll.Application.Common;
using Payroll.Domain.Common;

namespace Payroll.Api
{
    public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var problem = exception switch
            {
                DomainValidationException validation => new ValidationProblemDetails(
                    validation.Errors.ToDictionary(pair => pair.Key, pair => pair.Value))
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Validation failed",
                    Detail = validation.Message
                },
                NotFoundException => Create(StatusCodes.Status404NotFound, "Resource not found", exception.Message),
                InvalidCredentialsException => Create(StatusCodes.Status401Unauthorized, "Unauthorized", exception.Message),
                ConflictException => Create(StatusCodes.Status409Conflict, "Conflict", exception.Message),
                BusinessRuleException => Create(StatusCodes.Status422UnprocessableEntity, "Business rule violated", exception.Message),
                DbUpdateException => Create(StatusCodes.Status409Conflict, "Conflict", "The change conflicts with existing data."),
                BadHttpRequestException => Create(StatusCodes.Status400BadRequest, "Invalid request", "The request body or parameters are malformed."),
                _ => null
            };

            if (problem is null)
            {
                logger.LogError(exception, "Unhandled exception");
                problem = Create(StatusCodes.Status500InternalServerError, "Server error", "An unexpected error occurred.");
            }
            else
            {
                logger.LogWarning("Request failed with {Status}: {Message}", problem.Status, exception.Message);
            }

            problem.Instance = httpContext.Request.Path;
            problem.Extensions["traceId"] = httpContext.TraceIdentifier;

            httpContext.Response.StatusCode = problem.Status!.Value;
            await httpContext.Response.WriteAsJsonAsync(problem, problem.GetType(), options: null,
                contentType: "application/problem+json", cancellationToken);

            return true;
        }

        private static ProblemDetails Create(int status, string title, string detail) =>
            new() { Status = status, Title = title, Detail = detail };
    }
}
