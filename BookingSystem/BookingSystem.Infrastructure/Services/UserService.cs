
using BookingSystem.Application.Interfaces;
using BookingSystem.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace BookingSystem.Infrastructure.Services;

public class UserService(UserManager<ApplicationUser> userManager) : IUserService
{
    public Task<ApplicationUser?> FindByIdAsync(string userId, CancellationToken cancellationToken)
    {
        return userManager.FindByIdAsync(userId);
    }

    public Task<IdentityResult> AddToRoleAsync(ApplicationUser user, string role, CancellationToken cancellationToken)
    {
        return userManager.AddToRoleAsync(user, role);
    }

    public Task<bool> IsPasswordValidAsync(ApplicationUser user, string password, CancellationToken cancellationToken   )
    {
        return userManager.CheckPasswordAsync(user, password);
    }

    public Task<IdentityResult> CreateAsync(ApplicationUser user, string password, CancellationToken cancellationToken)
    {
        return userManager.CreateAsync(user, password);
    }

    public Task<IdentityResult> DeleteAsync(ApplicationUser user, CancellationToken cancellationToken)
    {
        return userManager.DeleteAsync(user);
    }

    public Task<IdentityResult> UpdateAsync(ApplicationUser user, CancellationToken cancellationToken)
    {
        return userManager.UpdateAsync(user);
    }

    public Task<ApplicationUser?> FindByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return userManager.FindByEmailAsync(email);
    }

    public Task<IList<string>> GetRolesAsync(ApplicationUser user, CancellationToken cancellationToken)
    {
        return userManager.GetRolesAsync(user);
    }
}
