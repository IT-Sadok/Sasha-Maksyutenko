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
        var statistics = app.MapGroup("api/statistics").RequireAuthorization();

        statistics.MapGet("/hosts/revenue", async (IMediator mediator, CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetRevenueByHostQuery(), cancellationToken);
            return Results.Ok(result);
        });

        statistics.MapGet("/hosts/booking-count", async (IMediator mediator, CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetBookingCountByHostQuery(), cancellationToken);
            return Results.Ok(result);
        });

        statistics.MapGet("/hosts/top-by-revenue", async (
            decimal threshold,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetTopHostsByRevenueQuery(threshold), cancellationToken);
            return Results.Ok(result);
        });

        statistics.MapGet("/hosts/average-booking-duration", async (IMediator mediator, CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetAvgDurationByHostQuery(), cancellationToken);
            return Results.Ok(result);
        });

        statistics.MapGet("/apartments/price-quantiles", async (IMediator mediator, CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetPriceQuantilesQuery(), cancellationToken);
            return Results.Ok(result);
        });

        return app;
    }
}