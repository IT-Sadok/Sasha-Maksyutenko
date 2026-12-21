

using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Models;
using MediatR;

namespace BookingSystem.Application.Features.Statistics.Queries.GetRevenueByHost;

public class GetRevenueByHostQueryHandler(IStatisticsRepository statisticsRepository)
    : IRequestHandler<GetRevenueByHostQuery, IEnumerable<HostRevenueModel>>
{
    public async Task<IEnumerable<HostRevenueModel>> Handle(
        GetRevenueByHostQuery request,
        CancellationToken cancellationToken)
    {
        return await statisticsRepository.GetRevenueByHostAsync(cancellationToken);
    }
}
