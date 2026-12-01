
namespace BookingSystem.Application.DTOs
{
    public record AuthResponse(string JwtToken, Guid UserId, string Role);
}
