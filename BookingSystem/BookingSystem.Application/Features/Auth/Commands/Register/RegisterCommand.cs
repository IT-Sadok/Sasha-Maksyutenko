using BookingSystem.Application.Common;
using BookingSystem.Application.DTOs;
using MediatR;

namespace BookingSystem.Application.Features.Auth.Commands.Register;

public record RegisterCommand(string Name, string Email, string Password, string Role)
    : IRequest<Result<AuthResponse>>;
