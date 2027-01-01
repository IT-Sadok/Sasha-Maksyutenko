using BookingSystem.Application.Common;
using MediatR;

namespace BookingSystem.Application.Features.Auth.Commands.UpdateAccount;

public record UpdateAccountCommand(string? Name, string? Email) : IRequest<Result>;
