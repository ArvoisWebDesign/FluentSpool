using FluentSpool.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FluentSpool.Services
{
    public interface IUserLoadingService
    {
        Task<ApplicationUser?> GetUserAsync(ClaimsPrincipal principal);
    }

    public class UserLoadingService(IDbContextFactory<ApplicationDbContext> contextFactory) : IUserLoadingService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory = contextFactory;

        public async Task<ApplicationUser?> GetUserAsync(ClaimsPrincipal principal)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var userStore = new UserStore<ApplicationUser>(context);
            var userManager = new UserManager<ApplicationUser>(
                userStore,
                null, null, null, null, null, null, null, null);

            return await userManager.GetUserAsync(principal);
        }
    }
}
