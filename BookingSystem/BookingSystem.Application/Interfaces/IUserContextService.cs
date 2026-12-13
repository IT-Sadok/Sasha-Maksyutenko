using BookingSystem.Application.Models;

namespace BookingSystem.Application.Interfaces;

public interface IUserContextService
{
    UserContext GetUserContext();
}
