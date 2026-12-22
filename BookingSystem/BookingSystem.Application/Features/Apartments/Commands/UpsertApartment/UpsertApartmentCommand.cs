
using BookingSystem.Application.Models;
using BookingSystem.Domain.Enums;
using MediatR;

namespace BookingSystem.Application.Features.Apartments.Commands.UpsertApartment;

public record UpsertApartmentCommand(
    Guid Id,
    string Name,
    decimal Price,
    int NumberOfRooms,
    ApartmentStatus Status,
    string? Metadata) : IRequest<ApartmentModel>;
