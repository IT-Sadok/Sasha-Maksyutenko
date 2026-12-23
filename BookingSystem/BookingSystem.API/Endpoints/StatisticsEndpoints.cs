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

        group.MapGet("/", async (
            string type,
            IMediator mediator,
            CancellationToken cancellationToken,
            decimal? threshold = null) =>
        {
            object result = type switch
            {
                "revenue-by-host" => await mediator.Send(new GetRevenueByHostQuery(), cancellationToken),
                "booking-count-by-host" => await mediator.Send(new GetBookingCountByHostQuery(), cancellationToken),
                "price-quantiles" => await mediator.Send(new GetPriceQuantilesQuery(), cancellationToken),
                "top-hosts-by-revenue" => threshold.HasValue
                    ? await mediator.Send(new GetTopHostsByRevenueQuery(threshold.Value), cancellationToken)
                    : throw new ArgumentException("threshold is required for top-hosts-by-revenue"),
                "avg-duration-by-host" => await mediator.Send(new GetAvgDurationByHostQuery(), cancellationToken),
                _ => throw new ArgumentException($"Unknown statistics type: {type}")
            };

            return Results.Ok(result);
        });

        return app;
    }
}
