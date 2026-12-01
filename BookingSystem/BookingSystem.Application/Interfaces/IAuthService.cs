using BookingSystem.Application.DTOs;

namespace BookingSystem.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterDTO registerDTO);
        Task<AuthResponse> LoginAsync(LoginRequest loginRequest);
    }
}
