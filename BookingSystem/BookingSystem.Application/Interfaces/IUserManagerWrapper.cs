
using BookingSystem.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace BookingSystem.Application.Interfaces
{
    public interface IUserManagerWrapper
    {
        Task<ApplicationUser?> FindByEmailAsync(string email, CancellationToken cancellationToken);
        Task<bool> IsPasswordValidAsync(ApplicationUser user, string password, CancellationToken cancellationToken);
        Task<IdentityResult> CreateAsync(ApplicationUser user, string password, CancellationToken cancellationToken);
        Task<IdentityResult> AddToRoleAsync(ApplicationUser user, string role, CancellationToken cancellationToken);
        Task<IList<string>> GetRolesAsync(ApplicationUser user, CancellationToken cancellationToken);
    }
}