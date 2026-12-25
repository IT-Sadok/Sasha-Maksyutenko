
using BookingSystem.Application.Models;
using MediatR;

namespace BookingSystem.Application.Features.Statistics.Queries.GetBookingCountByHost;

public record GetBookingCountByHostQuery : IRequest<IReadOnlyCollection<HostBookingCountModel>>;
