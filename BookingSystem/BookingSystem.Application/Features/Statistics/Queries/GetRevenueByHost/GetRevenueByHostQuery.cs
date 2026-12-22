
using BookingSystem.Application.Models;
using MediatR;

namespace BookingSystem.Application.Features.Statistics.Queries.GetRevenueByHost;

public record GetRevenueByHostQuery : IRequest<IReadOnlyCollection<HostRevenueModel>>;
