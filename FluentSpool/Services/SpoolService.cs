using FluentSpool.Data;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FluentSpool.Services
{
    public interface ISpoolService
    {
        Task<ClaimsPrincipal> GetClaimsPrincipalByAuthStateAsync(AuthenticationStateProvider authStateProvider);
        Task<Spool> GetSpoolByIdAsync(int spoolId, AuthenticationStateProvider authStateProvider);
        Task<List<Spool>> GetSpoolsAsync(AuthenticationStateProvider authStateProvider);
        Task AddSpoolAsync(Spool spool, AuthenticationStateProvider authStateProvider);
        Task UpdateSpoolAsync(Spool spool, AuthenticationStateProvider authStateProvider);
        Task DeleteSpoolAsync(int spoolId, AuthenticationStateProvider authStateProvider);
        Task<Nature> GetNatureAsync(int id);
        Task<List<Nature>> GetNaturesAsync();
    }

    public class SpoolService(IDbContextFactory<ApplicationDbContext> contextFactory, UserManager<ApplicationUser> userManager) : ISpoolService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory = contextFactory;
        private readonly UserManager<ApplicationUser> _userManager = userManager;

        public async Task<ClaimsPrincipal> GetClaimsPrincipalByAuthStateAsync(AuthenticationStateProvider authStateProvider)
        {
            var authState = await authStateProvider.GetAuthenticationStateAsync();
            var claimsPrincipal = authState.User;
            return claimsPrincipal;
        }

        public async Task<List<Spool>> GetSpoolsAsync(AuthenticationStateProvider authStateProvider)
        {
            var claimsPrincipal = await GetClaimsPrincipalByAuthStateAsync(authStateProvider).ConfigureAwait(false);

            if (claimsPrincipal.Identity is not null && claimsPrincipal.Identity.IsAuthenticated)
            {
                var applicationUserId = _userManager.GetUserId(claimsPrincipal);
                await using var context = await _contextFactory.CreateDbContextAsync().ConfigureAwait(false);

                return await context.Spool.Where(s => s.ApplicationUserId == applicationUserId)
                                          .Include(s => s.Nature)
                                          .ToListAsync()
                                          .ConfigureAwait(false);
            }
            else
            {
                throw new Exception("User not authenticated");
            }
        }

        public async Task<Spool> GetSpoolByIdAsync(int spoolId, AuthenticationStateProvider authStateProvider)
        {
            var claimsPrincipal = await GetClaimsPrincipalByAuthStateAsync(authStateProvider).ConfigureAwait(false);

            if (claimsPrincipal.Identity is not null && claimsPrincipal.Identity.IsAuthenticated)
            {
                var applicationUserId = _userManager.GetUserId(claimsPrincipal);
                await using var context = await _contextFactory.CreateDbContextAsync().ConfigureAwait(false);

                var spool = await context.Spool.Include(s => s.Nature)
                                               .FirstOrDefaultAsync(s => s.Id == spoolId && s.ApplicationUserId == applicationUserId)
                                               .ConfigureAwait(false);
                if (spool == null)
                {
                    throw new Exception("spool not found");
                }
                return spool;
            }
            else
            {
                throw new Exception("User not authenticated");
            }
        }

        public async Task AddSpoolAsync(Spool spool, AuthenticationStateProvider authStateProvider)
        {
            var claimsPrincipal = await GetClaimsPrincipalByAuthStateAsync(authStateProvider).ConfigureAwait(false);

            if (claimsPrincipal.Identity is not null && claimsPrincipal.Identity.IsAuthenticated)
            {
                spool.ApplicationUserId = _userManager.GetUserId(claimsPrincipal);
                await using var context = await _contextFactory.CreateDbContextAsync().ConfigureAwait(false);
                context.Spool.Add(spool);
                await context.SaveChangesAsync().ConfigureAwait(false);
            }
            else
            {
                throw new Exception("User not authenticated");
            }
        }

        public async Task UpdateSpoolAsync(Spool spool, AuthenticationStateProvider authStateProvider)
        {
            var claimsPrincipal = await GetClaimsPrincipalByAuthStateAsync(authStateProvider).ConfigureAwait(false);

            if (claimsPrincipal.Identity is not null && claimsPrincipal.Identity.IsAuthenticated)
            {
                await using var context = await _contextFactory.CreateDbContextAsync().ConfigureAwait(false);
                context.Entry(spool).State = EntityState.Modified;
                await context.SaveChangesAsync().ConfigureAwait(false);
            }
            else
            {
                throw new Exception("User not authenticated");
            }
        }

        public async Task DeleteSpoolAsync(int spoolId, AuthenticationStateProvider authStateProvider)
        {
            var claimsPrincipal = await GetClaimsPrincipalByAuthStateAsync(authStateProvider).ConfigureAwait(false);

            if (claimsPrincipal.Identity is not null && claimsPrincipal.Identity.IsAuthenticated)
            {
                await using var context = await _contextFactory.CreateDbContextAsync().ConfigureAwait(false);
                var spool = await context.Spool.FindAsync(spoolId).ConfigureAwait(false);
                if (spool != null)
                {
                    context.Spool.Remove(spool);
                    await context.SaveChangesAsync().ConfigureAwait(false);
                }
            }
            else
            {
                throw new Exception("User not authenticated");
            }
        }

        public async Task<Nature> GetNatureAsync(int id)
        {
            await using var context = await _contextFactory.CreateDbContextAsync().ConfigureAwait(false);
            var nature = await context.Nature.FindAsync(id).ConfigureAwait(false);
            if (nature == null)
            {
                throw new Exception("Nature not found");
            }
            return nature;
        }

        public async Task<List<Nature>> GetNaturesAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync().ConfigureAwait(false);
            return await context.Nature.ToListAsync().ConfigureAwait(false);
        }
    }
}
