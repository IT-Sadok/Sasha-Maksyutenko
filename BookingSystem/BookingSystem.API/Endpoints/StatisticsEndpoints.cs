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
        var hosts = app.MapGroup("api/hosts/statistics").RequireAuthorization();

        hosts.MapGet("/revenue", async (IMediator mediator, CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetRevenueByHostQuery(), cancellationToken);
            return Results.Ok(result);
        });

        hosts.MapGet("/booking-count", async (IMediator mediator, CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetBookingCountByHostQuery(), cancellationToken);
            return Results.Ok(result);
        });

        hosts.MapGet("/top-by-revenue", async (
            decimal threshold,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetTopHostsByRevenueQuery(threshold), cancellationToken);
            return Results.Ok(result);
        });

        hosts.MapGet("/avg-duration", async (IMediator mediator, CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetAvgDurationByHostQuery(), cancellationToken);
            return Results.Ok(result);
        });

        var apartments = app.MapGroup("api/apartments/statistics").RequireAuthorization();

        apartments.MapGet("/price-quantiles", async (IMediator mediator, CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetPriceQuantilesQuery(), cancellationToken);
            return Results.Ok(result);
        });

        return app;
    }
}
