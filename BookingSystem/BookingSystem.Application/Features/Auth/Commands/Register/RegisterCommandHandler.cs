using BookingSystem.Application.Common;
using BookingSystem.Application.DTOs;
using BookingSystem.Application.Interfaces;
using BookingSystem.Domain.Entities;
using MediatR;

namespace BookingSystem.Application.Features.Auth.Commands.Register
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<AuthResponse>>
    {
        private readonly IUserService _userService;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        public RegisterCommandHandler(IJwtTokenGenerator jwtTokenGenerator, IUserService userService)
        {
            _jwtTokenGenerator = jwtTokenGenerator;
            _userService = userService;
        }
        public async Task<Result<AuthResponse>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var user = new ApplicationUser
            {
                Name = request.Name,
                UserName = request.Email,
                Email = request.Email
            };
            var result = await _userService.CreateAsync(user, request.Password, cancellationToken);
            if (!result.Succeeded)
                return Result<AuthResponse>.Failure(string.Join(", ", result.Errors.Select(e => e.Description)));
            await _userService.AddToRoleAsync(user, request.Role, cancellationToken);
            return Result<AuthResponse>.Success(new AuthResponse(_jwtTokenGenerator.GenerateToken(user, request.Role), Guid.Parse(user.Id), request.Role));
        }
    }
}
