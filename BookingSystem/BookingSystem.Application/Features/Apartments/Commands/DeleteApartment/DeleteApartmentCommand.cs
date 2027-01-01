using MediatR;

namespace BookingSystem.Application.Features.Apartments.Commands.DeleteApartment;

public record DeleteApartmentCommand(Guid Id) : IRequest;
