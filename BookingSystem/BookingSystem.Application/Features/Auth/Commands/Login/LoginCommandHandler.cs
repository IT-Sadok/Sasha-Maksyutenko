using BookingSystem.Application.Common;
using BookingSystem.Application.DTOs;
using BookingSystem.Application.Interfaces;
using MediatR;

namespace BookingSystem.Application.Features.Auth.Commands.Login
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthResponse>>
    {
        private readonly IUserService _userService;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        public LoginCommandHandler(IUserService userService, IJwtTokenGenerator jwtTokenGenerator)
        {
            _userService = userService;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<Result<AuthResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userService.FindByEmailAsync(request.Email, cancellationToken);

            if (user == null || !await _userService.IsPasswordValidAsync(user, request.Password, cancellationToken))
                return Result<AuthResponse>.Failure("Invalid credentials");
            var roles = await _userService.GetRolesAsync(user, cancellationToken);
            return Result<AuthResponse>.Success(new AuthResponse(_jwtTokenGenerator.GenerateToken(user, roles.First()), Guid.Parse(user.Id), roles.First()));
        }
    }
}
