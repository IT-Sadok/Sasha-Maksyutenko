using BookingSystem.Application.Common;
using BookingSystem.Application.DTOs;
using MediatR;

namespace BookingSystem.Application.Features.Auth.Commands.Login;

public record LoginCommand(string Email, string Password)
    : IRequest<Result<AuthResponse>>;