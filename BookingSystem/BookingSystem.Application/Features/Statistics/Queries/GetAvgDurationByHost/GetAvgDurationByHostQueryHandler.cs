
using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Models;
using MediatR;

namespace BookingSystem.Application.Features.Statistics.Queries.GetAvgDurationByHost;

public class GetAvgDurationByHostQueryHandler(IStatisticsRepository statisticsRepository)
    : IRequestHandler<GetAvgDurationByHostQuery, IReadOnlyCollection<HostAvgDurationModel>>
{
    public async Task<IReadOnlyCollection<HostAvgDurationModel>> Handle(
        GetAvgDurationByHostQuery request,
        CancellationToken cancellationToken)
    {
        return await statisticsRepository.GetAvgBookingDurationByHostAsync(cancellationToken);
    }
}
