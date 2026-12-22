

using BookingSystem.Application.Models;
using MediatR;

namespace BookingSystem.Application.Features.Statistics.Queries.GetTopHostsByRevenue;

public record GetTopHostsByRevenueQuery(decimal Threshold) : IRequest<IReadOnlyCollection<HostRevenueModel>>;
