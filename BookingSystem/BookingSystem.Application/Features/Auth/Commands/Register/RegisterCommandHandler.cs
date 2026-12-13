using BookingSystem.Application.Common;
using BookingSystem.Application.Models;
using BookingSystem.Application.Interfaces;
using BookingSystem.Domain.Entities;
using MediatR;

namespace BookingSystem.Application.Features.Auth.Commands.Register;

public class RegisterCommandHandler(IJwtTokenGenerator jwtTokenGenerator, IUserService userService)
    : IRequestHandler<RegisterCommand, Result<AuthResponse>>
{
    public async Task<Result<AuthResponse>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var user = new ApplicationUser
        {
            Name = request.Name,
            UserName = request.Email,
            Email = request.Email
        };
        var result = await userService.CreateAsync(user, request.Password, cancellationToken);
        if (!result.Succeeded)
            return Result<AuthResponse>.Failure(string.Join(", ", result.Errors.Select(e => e.Description)));
        await userService.AddToRoleAsync(user, request.Role, cancellationToken);
        return Result<AuthResponse>.Success(new AuthResponse(jwtTokenGenerator.GenerateToken(user, request.Role), Guid.Parse(user.Id), request.Role));
    }
}
