
using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Models;
using MediatR;

namespace BookingSystem.Application.Features.Statistics.Queries.GetBookingCountByHost;

public class GetBookingCountByHostQueryHandler(IStatisticsRepository statisticsRepository)
    : IRequestHandler<GetBookingCountByHostQuery, IReadOnlyCollection<HostBookingCountModel>>
{
    public async Task<IReadOnlyCollection<HostBookingCountModel>> Handle(
        GetBookingCountByHostQuery request,
        CancellationToken cancellationToken)
    {
        return await statisticsRepository.GetBookingCountByHostAsync(cancellationToken);
    }
}
