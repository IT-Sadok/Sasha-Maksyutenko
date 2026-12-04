using BookingSystem.Application.DTOs;
using BookingSystem.Application.Interfaces;
using BookingSystem.Domain.Entities;
using BookingSystem.Application.Exceptions;

namespace BookingSystem.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IUserManagerWrapper _userManager;
    private readonly IJwtTokenGenerator _tokenGenerator;
    public AuthService(IUserManagerWrapper userManager, IJwtTokenGenerator tokenGenerator)
    {
        _userManager = userManager;
        _tokenGenerator = tokenGenerator;
    }
    public async Task<AuthResponse> LoginAsync(LoginRequest loginRequest, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(loginRequest.Email,cancellationToken);

        if (user==null || !await _userManager.IsPasswordValidAsync(user, loginRequest.Password, cancellationToken)) throw new UnauthorizedException("Invalid credentials");
        var roles = await _userManager.GetRolesAsync(user, cancellationToken);
        return new AuthResponse(_tokenGenerator.GenerateToken(user, roles.First()), Guid.Parse(user.Id), roles.First());
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest registerRequest, CancellationToken cancellationToken)
    {
        var user = new ApplicationUser
        {
            Name = registerRequest.Name,
            UserName = registerRequest.Email,
            Email = registerRequest.Email
        };
        var result = await _userManager.CreateAsync(user, registerRequest.Password,cancellationToken);
        if (!result.Succeeded) throw new ArgumentException(string.Join(" ,", result.Errors.Select(e=>e.Description)));
        await _userManager.AddToRoleAsync(user, registerRequest.Role,cancellationToken);
        return new AuthResponse(_tokenGenerator.GenerateToken(user, registerRequest.Role), Guid.Parse(user.Id), registerRequest.Role);
    }
}
