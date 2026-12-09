

using BookingSystem.Application.DTOs;
using MediatR;

namespace BookingSystem.Application.Features.Apartments.Queries.GetApartments;

public record GetApartmentsQuery : IRequest<IEnumerable<ApartmentDto>>;
