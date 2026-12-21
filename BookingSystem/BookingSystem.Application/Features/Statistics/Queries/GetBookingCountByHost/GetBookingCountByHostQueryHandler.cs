
using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Models;
using MediatR;

namespace BookingSystem.Application.Features.Statistics.Queries.GetBookingCountByHost;

public class GetBookingCountByHostQueryHandler(IStatisticsRepository statisticsRepository)
    : IRequestHandler<GetBookingCountByHostQuery, IEnumerable<HostBookingCountModel>>
{
    public async Task<IEnumerable<HostBookingCountModel>> Handle(
        GetBookingCountByHostQuery request,
        CancellationToken cancellationToken)
    {
        return await statisticsRepository.GetBookingCountByHostAsync(cancellationToken);
    }
}
