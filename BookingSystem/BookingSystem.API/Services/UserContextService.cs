using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Models;
using System.Security.Claims;

namespace BookingSystem.API.Services;

public class UserContextService:IUserContextService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    public UserContextService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }
    public UserContext GetUserContext()
    {
        var userId = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException();
        return new UserContext { UserId = userId };
    }
}
