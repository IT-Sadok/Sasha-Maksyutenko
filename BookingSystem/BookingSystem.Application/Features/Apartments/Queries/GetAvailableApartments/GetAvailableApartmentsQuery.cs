using BookingSystem.Application.Models;
using MediatR;

namespace BookingSystem.Application.Features.Apartments.Queries.GetAvailableApartments;

public record GetAvailableApartmentsQuery(DateTime Start, DateTime End) : IRequest<IEnumerable<ApartmentModel>>;

