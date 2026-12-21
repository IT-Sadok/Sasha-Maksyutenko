

using BookingSystem.Application.Models;

namespace BookingSystem.Application.Interfaces;

public interface IStatisticsRepository
{
    Task<IEnumerable<HostRevenueModel>> GetRevenueByHostAsync(CancellationToken cancellationToken);
    Task<IEnumerable<HostBookingCountModel>> GetBookingCountByHostAsync(CancellationToken cancellationToken);
    Task<IEnumerable<HostRevenueModel>> GetTopHostsByRevenueAsync(decimal threshold, CancellationToken cancellationToken);
    Task<PriceQuantilesModel> GetPriceQuantilesAsync(CancellationToken cancellationToken);
    Task<IEnumerable<HostAvgDurationModel>> GetAvgBookingDurationByHostAsync(CancellationToken cancellationToken);
}
