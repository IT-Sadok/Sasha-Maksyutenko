using BookingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.API.Middleware;

public sealed class ImportStatusMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, AppDbContext dbContext)
    {
        var importStatus = await dbContext.ImportStatuses
            .AsNoTracking()
            .SingleOrDefaultAsync(status => status.Id == 1, context.RequestAborted);

        if (importStatus?.IsImporting == true)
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
