
using BookingSystem.Application.Models;
using MediatR;

namespace BookingSystem.Application.Features.Statistics.Queries.GetAvgDurationByHost;

public record GetAvgDurationByHostQuery : IRequest<IReadOnlyCollection<HostAvgDurationModel>>;
