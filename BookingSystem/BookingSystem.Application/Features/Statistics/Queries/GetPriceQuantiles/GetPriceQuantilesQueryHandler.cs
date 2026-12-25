
using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Models;
using MediatR;

namespace BookingSystem.Application.Features.Statistics.Queries.GetPriceQuantiles;

public class GetPriceQuantilesQueryHandler(IStatisticsRepository statisticsRepository)
    : IRequestHandler<GetPriceQuantilesQuery, PriceQuantilesModel>
{
    public async Task<PriceQuantilesModel> Handle(
        GetPriceQuantilesQuery request,
        CancellationToken cancellationToken)
    {
        return await statisticsRepository.GetPriceQuantilesAsync(cancellationToken);
    }
}
