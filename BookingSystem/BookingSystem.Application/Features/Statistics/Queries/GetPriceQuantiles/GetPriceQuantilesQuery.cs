
using BookingSystem.Application.Models;
using MediatR;

namespace BookingSystem.Application.Features.Statistics.Queries.GetPriceQuantiles;

public record GetPriceQuantilesQuery : IRequest<PriceQuantilesModel>;
