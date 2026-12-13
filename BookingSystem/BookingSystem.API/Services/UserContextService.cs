using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Models;
using System.Security.Claims;

namespace BookingSystem.API.Services;

public class UserContextService(IHttpContextAccessor httpContextAccessor) : IUserContextService
{
    public UserContext GetUserContext()
    {
        var userId = httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException();
        return new UserContext { UserId = userId };
    }
}
