using BookingSystem.API.Services;

namespace BookingSystem.API.Middleware;

public sealed class ImportStatusMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ImportStatusService importStatusService)
    {
        if (importStatusService.IsImporting)
        {
            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Data import is in progress."
            });
            return;
        }

        await next(context);
    }
}
