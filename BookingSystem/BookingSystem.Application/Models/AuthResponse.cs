
namespace BookingSystem.Application.Models;

public record AuthResponse(string JwtToken, Guid UserId, string Role);
