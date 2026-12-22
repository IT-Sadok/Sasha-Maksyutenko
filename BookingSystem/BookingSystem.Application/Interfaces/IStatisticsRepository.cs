
using BookingSystem.Application.Models;

namespace BookingSystem.Application.Interfaces;

public interface IStatisticsRepository
{
    Task<IReadOnlyCollection<HostRevenueModel>> GetRevenueByHostAsync(CancellationToken cancellationToken);
    Task<IReadOnlyCollection<HostBookingCountModel>> GetBookingCountByHostAsync(CancellationToken cancellationToken);
    Task<IReadOnlyCollection<HostRevenueModel>> GetTopHostsByRevenueAsync(decimal threshold, CancellationToken cancellationToken);
    Task<PriceQuantilesModel> GetPriceQuantilesAsync(CancellationToken cancellationToken);
    Task<IReadOnlyCollection<HostAvgDurationModel>> GetAvgBookingDurationByHostAsync(CancellationToken cancellationToken);
}
