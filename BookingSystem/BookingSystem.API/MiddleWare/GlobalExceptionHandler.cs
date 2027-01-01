
using BookingSystem.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace BookingSystem.API.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (statusCode, response) = exception switch
        {
            UnauthorizedException ex => (StatusCodes.Status401Unauthorized, new { error = ex.Message }),
            NotFoundException ex => (StatusCodes.Status404NotFound, new { error = ex.Message }),
            ConflictException ex => (StatusCodes.Status409Conflict, new { error = ex.Message }),
            ArgumentException ex => (StatusCodes.Status400BadRequest, new { error = ex.Message }),
            _ => (StatusCodes.Status500InternalServerError, new { error = exception.Message })
        };

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);
        return true;
    }
}
