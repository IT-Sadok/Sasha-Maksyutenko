

using BookingSystem.Application.DTOs;
using MediatR;

namespace BookingSystem.Application.Features.Apartments.Commands.CreateApartment;

public record CreateApartmentCommand(string Name, decimal Price, int NumberOfRooms, bool IsAvailable, string HostId)
    : IRequest<ApartmentDto>;