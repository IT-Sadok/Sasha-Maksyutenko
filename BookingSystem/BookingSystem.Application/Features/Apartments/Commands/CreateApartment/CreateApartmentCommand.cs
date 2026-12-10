
using BookingSystem.Application.Models;
using BookingSystem.Domain.Enums;
using MediatR;

namespace BookingSystem.Application.Features.Apartments.Commands.CreateApartment;

public record CreateApartmentCommand(string Name, decimal Price, int NumberOfRooms, ApartmentStatus Status)
    : IRequest<ApartmentModel>;
