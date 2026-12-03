
using BookingSystem.Application.Interfaces;
using BookingSystem.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace BookingSystem.Infrastructure.Services
{
    public class UserManagerWrapper : IUserManagerWrapper
    {
        private readonly UserManager<ApplicationUser> _userManager;
        public UserManagerWrapper(UserManager<ApplicationUser>userManager)
        {
            _userManager = userManager;
        }
        public Task<IdentityResult> AddToRoleAsync(ApplicationUser user, string role, CancellationToken cancellationToken)
        {
            return _userManager.AddToRoleAsync(user, role);
        }

        public Task<bool> IsPasswordValidAsync(ApplicationUser user, string password, CancellationToken cancellationToken   )
        {
            return _userManager.CheckPasswordAsync(user, password);
        }

        public Task<IdentityResult> CreateAsync(ApplicationUser user, string password, CancellationToken cancellationToken)
        {
            return _userManager.CreateAsync(user, password);
        }

        public Task<ApplicationUser?> FindByEmailAsync(string email, CancellationToken cancellationToken)
        {
            return _userManager.FindByEmailAsync(email);
        }

        public Task<IList<string>> GetRolesAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            return _userManager.GetRolesAsync(user);
        }
    }
}
