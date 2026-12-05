using BookingSystem.Application.DTOs;
using BookingSystem.Application.Interfaces;
using BookingSystem.Domain.Entities;
using BookingSystem.Application.Common;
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
    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest loginRequest, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(loginRequest.Email,cancellationToken);

        if (user == null || !await _userManager.IsPasswordValidAsync(user, loginRequest.Password, cancellationToken))
            return Result<AuthResponse>.Failure("Invalid credentials");
        var roles = await _userManager.GetRolesAsync(user, cancellationToken);
        return Result<AuthResponse>.Success(new AuthResponse(_tokenGenerator.GenerateToken(user, roles.First()), Guid.Parse(user.Id), roles.First()));
    }

    public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest registerRequest, CancellationToken cancellationToken)
    {
        var user = new ApplicationUser
        {
            Name = registerRequest.Name,
            UserName = registerRequest.Email,
            Email = registerRequest.Email
        };
        var result = await _userManager.CreateAsync(user, registerRequest.Password,cancellationToken);
        if (!result.Succeeded)
            return Result<AuthResponse>.Failure(string.Join(", ", result.Errors.Select(e => e.Description)));
        await _userManager.AddToRoleAsync(user, registerRequest.Role, cancellationToken);
        return Result<AuthResponse>.Success(new AuthResponse(_tokenGenerator.GenerateToken(user, registerRequest.Role), Guid.Parse(user.Id), registerRequest.Role));
    }
}
