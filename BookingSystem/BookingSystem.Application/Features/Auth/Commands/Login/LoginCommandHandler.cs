using BookingSystem.Application.Common;
using BookingSystem.Application.Models;
using BookingSystem.Application.Interfaces;
using MediatR;

namespace BookingSystem.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler(IUserService userService, IJwtTokenGenerator jwtTokenGenerator)
    : IRequestHandler<LoginCommand, Result<AuthResponse>>
{
    public async Task<Result<AuthResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userService.FindByEmailAsync(request.Email, cancellationToken);

        if (user == null || !await userService.IsPasswordValidAsync(user, request.Password, cancellationToken))
            return Result<AuthResponse>.Failure("Invalid credentials");
        var roles = await userService.GetRolesAsync(user, cancellationToken);
        return Result<AuthResponse>.Success(new AuthResponse(jwtTokenGenerator.GenerateToken(user, roles.First()), Guid.Parse(user.Id), roles.First()));
    }
}
