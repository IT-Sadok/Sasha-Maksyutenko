using BookingSystem.Application.DTOs;
using BookingSystem.Application.Interfaces;
using BookingSystem.Domain.Entities;
using BookingSystem.Application.Options;
using BookingSystem.Application.Exceptions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BookingSystem.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserManagerWrapper _userManager;
        private readonly IOptions<JwtOptions> _jwtOptions;
        public AuthService(IUserManagerWrapper userManager,IOptions<JwtOptions> jwtOptions)
        {
            _userManager = userManager;
            _jwtOptions = jwtOptions;
        }
        public async Task<AuthResponse> LoginAsync(LoginRequest loginRequest, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(loginRequest.Email,cancellationToken);
            
            if (user==null || !await _userManager.IsPasswordValidAsync(user, loginRequest.Password, cancellationToken)) throw new UnauthorizedException("Invalid credentials");
            var roles = await _userManager.GetRolesAsync(user, cancellationToken);
            return new AuthResponse(GenerateJwtToken(user, roles.First()), Guid.Parse(user.Id), roles.First());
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
            return new AuthResponse(GenerateJwtToken(user,registerRequest.Role), Guid.Parse(user.Id), registerRequest.Role);
        }

        private string GenerateJwtToken(ApplicationUser user,string role)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, role)
            };
            var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.Value.Secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token =new JwtSecurityToken(
                expires:DateTime.UtcNow.AddHours(_jwtOptions.Value.ExpirationHours),
                claims: claims,
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
