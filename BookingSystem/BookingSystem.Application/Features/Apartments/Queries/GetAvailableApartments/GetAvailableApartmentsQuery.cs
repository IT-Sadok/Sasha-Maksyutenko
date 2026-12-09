using BookingSystem.Application.DTOs;
using MediatR;

namespace BookingSystem.Application.Features.Apartments.Queries.GetAvailableApartments;

public record GetAvailableApartmentsQuery(DateTime Start, DateTime End) : IRequest<IEnumerable<ApartmentDto>>;

