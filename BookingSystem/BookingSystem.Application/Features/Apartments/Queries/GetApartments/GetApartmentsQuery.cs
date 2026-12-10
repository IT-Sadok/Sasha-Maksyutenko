

using BookingSystem.Application.Models;
using MediatR;

namespace BookingSystem.Application.Features.Apartments.Queries.GetApartments;

public record GetApartmentsQuery : IRequest<IEnumerable<ApartmentModel>>;
