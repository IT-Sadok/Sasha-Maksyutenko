using BookingSystem.Application.Features.Statistics.Queries.GetAvgDurationByHost;
using BookingSystem.Application.Features.Statistics.Queries.GetBookingCountByHost;
using BookingSystem.Application.Features.Statistics.Queries.GetPriceQuantiles;
using BookingSystem.Application.Features.Statistics.Queries.GetRevenueByHost;
using BookingSystem.Application.Features.Statistics.Queries.GetTopHostsByRevenue;
using MediatR;

namespace BookingSystem.API.Endpoints;

public static class StatisticsEndpoints
{
    public static IEndpointRouteBuilder MapStatisticsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/statistics").RequireAuthorization();

        group.MapGet("/revenue-by-host", async (IMediator mediator, CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetRevenueByHostQuery(), cancellationToken);
            return Results.Ok(result);
        });

        group.MapGet("/booking-count-by-host", async (IMediator mediator, CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetBookingCountByHostQuery(), cancellationToken);
            return Results.Ok(result);
        });

        group.MapGet("/price-quantiles", async (IMediator mediator, CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetPriceQuantilesQuery(), cancellationToken);
            return Results.Ok(result);
        });

        group.MapGet("/top-hosts-by-revenue", async (
            decimal threshold,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(
                new GetTopHostsByRevenueQuery(threshold),
                cancellationToken);
            return Results.Ok(result);
        });

        group.MapGet("/avg-duration-by-host", async (IMediator mediator, CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetAvgDurationByHostQuery(), cancellationToken);
            return Results.Ok(result);
        });

        return app;
    }
}
