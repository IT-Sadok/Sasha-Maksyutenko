

using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Models;
using MediatR;

namespace BookingSystem.Application.Features.Statistics.Queries.GetTopHostsByRevenue;

public class GetTopHostsByRevenueQueryHandler(IStatisticsRepository statisticsRepository)
    : IRequestHandler<GetTopHostsByRevenueQuery, IEnumerable<HostRevenueModel>>
{
    public async Task<IEnumerable<HostRevenueModel>> Handle(
        GetTopHostsByRevenueQuery request,
        CancellationToken cancellationToken)
    {
        return await statisticsRepository.GetTopHostsByRevenueAsync(request.Threshold, cancellationToken);
    }
}
