using BookingSystem.Application.DTOs;
using MediatR;

namespace BookingSystem.Application.Features.Apartments.Queries.GetApartmentById;

public record GetApartmentByIdQuery(Guid Id) : IRequest<ApartmentDto?>;
